using System.Text.Json;

namespace ErogzDebloater.Core;

/// <summary>Detect / plan / apply / revert orchestration. The only entry point the UI and CLI use.</summary>
public sealed class TweakEngine
{
    private static readonly JsonSerializerOptions ActionSerializerOptions = new();

    private readonly IRegistryProvider _registry;
    private readonly IProcessRunner _process;
    private readonly AppxService _appx;
    private readonly BackupService _backup;
    private readonly JournalStore _journals;
    private readonly ActionInspector _inspector;

    public TweakEngine(
        TweakCatalog catalog,
        IRegistryProvider registry,
        IProcessRunner process,
        AppxService appx,
        BackupService backup,
        JournalStore journals)
    {
        Catalog = catalog;
        _registry = registry;
        _process = process;
        _appx = appx;
        _backup = backup;
        _journals = journals;
        _inspector = new ActionInspector(registry, process, appx);
    }

    public TweakCatalog Catalog { get; }

    public IReadOnlyList<TweakDefinition> Tweaks => Catalog.Tweaks;

    public static TweakEngine CreateDefault()
    {
        var process = new ProcessRunner();
        return new TweakEngine(
            TweakCatalog.LoadDefault(),
            new WindowsRegistryProvider(),
            process,
            new AppxService(process),
            new BackupService(process),
            JournalStore.CreateDefault());
    }

    public async Task<TweakState> DetectAsync(TweakDefinition tweak, CancellationToken ct)
    {
        try
        {
            var states = new List<bool?>();
            foreach (var action in tweak.Actions)
            {
                states.Add(await _inspector.DetectAsync(action, ct).ConfigureAwait(false));
            }

            var known = states.Where(s => s is not null).ToList();
            if (known.Count == 0)
            {
                return TweakState.Unknown;
            }

            return known.All(s => s == true) ? TweakState.Applied : TweakState.NotApplied;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return TweakState.Unknown;
        }
    }

    /// <summary>Detection for the whole catalog. Primes the package list once, then runs in parallel.</summary>
    public async Task<IReadOnlyDictionary<string, TweakState>> DetectAllAsync(
        IReadOnlyList<TweakDefinition>? tweaks,
        IProgress<EngineProgress>? progress,
        CancellationToken ct)
    {
        tweaks ??= Tweaks;
        var results = new Dictionary<string, TweakState>(StringComparer.OrdinalIgnoreCase);

        if (tweaks.Any(t => t.Actions.Any(a => a.Type.Equals("appx", StringComparison.OrdinalIgnoreCase))))
        {
            try
            {
                await _appx.GetInstalledNamesAsync(ct).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                // Package list unavailable; appx tweaks fall back to Unknown.
            }
        }

        var done = 0;
        foreach (var tweak in tweaks)
        {
            results[tweak.Id] = await DetectAsync(tweak, ct).ConfigureAwait(false);
            progress?.Report(new EngineProgress(tweak.Name, ++done, tweaks.Count));
        }

        return results;
    }

    /// <summary>Dry-run: what would change, with current values. Touches nothing.</summary>
    public async Task<IReadOnlyList<PlanLine>> PlanAsync(IReadOnlyList<TweakDefinition> tweaks, CancellationToken ct)
    {
        var lines = new List<PlanLine>();
        foreach (var tweak in tweaks)
        {
            foreach (var action in tweak.Actions)
            {
                string change;
                try
                {
                    change = await _inspector.DescribeAsync(action, ct).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    change = $"Okunamadı: {ex.Message}";
                }

                lines.Add(new PlanLine(tweak.Id, tweak.Name, change, tweak.Risk));
            }
        }

        return lines;
    }

    public async Task<ApplyResult> ApplyAsync(
        IReadOnlyList<TweakDefinition> tweaks,
        ApplyOptions options,
        IProgress<EngineProgress>? progress,
        CancellationToken ct)
    {
        var warnings = new List<string>();
        var actions = tweaks.SelectMany(t => t.Actions.Select(a => (Tweak: t, Action: a))).ToList();
        var started = DateTimeOffset.Now;

        string? restoreStatus = null;
        if (options.CreateRestorePoint)
        {
            var (_, status) = await _backup.TryCreateRestorePointAsync(ct).ConfigureAwait(false);
            restoreStatus = status;
            if (status != "Restore point created.")
            {
                warnings.Add($"{status} Registry anahtarları yine de yedeklenecek.");
            }
        }

        var sessionDirectory = Path.Combine(_journals.RootDirectory, "backups", started.ToString("yyyyMMdd-HHmmss"));
        var registryBackups = options.ExportRegistry
            ? await _backup.ExportRegistryKeysAsync(actions.Select(a => a.Action), sessionDirectory, ct).ConfigureAwait(false)
            : [];
        if (options.ExportRegistry && registryBackups.Count == 0)
        {
            warnings.Add("Yedeklenecek registry anahtarı bulunamadı (değişiklikler yeni anahtar oluşturabilir).");
        }

        using var session = _journals.Begin(new JournalSessionInfo
        {
            Started = started,
            Machine = Environment.MachineName,
            User = Environment.UserName,
            OsVersion = Environment.OSVersion.VersionString,
            TweakIds = tweaks.Select(t => t.Id).ToList(),
            RestorePoint = restoreStatus,
            RegistryBackups = registryBackups,
        });

        var applied = 0;
        var failed = 0;
        var done = 0;

        foreach (var (tweak, action) in actions)
        {
            ct.ThrowIfCancellationRequested();
            progress?.Report(new EngineProgress($"{tweak.Name}", done, actions.Count));

            string? before = null;
            try
            {
                before = await _inspector.CaptureAsync(action, ct).ConfigureAwait(false);
                var error = await _inspector.ApplyAsync(action, ct).ConfigureAwait(false);
                if (error is null)
                {
                    applied++;
                }
                else
                {
                    failed++;
                    warnings.Add($"{tweak.Name}: {error}");
                }

                session.Record(new JournalEntry
                {
                    Timestamp = DateTimeOffset.Now,
                    TweakId = tweak.Id,
                    ActionJson = JsonSerializer.Serialize(action, ActionSerializerOptions),
                    Summary = await SafeDescribeAsync(action, ct).ConfigureAwait(false),
                    Before = before,
                    After = error is null ? "ok" : "failed",
                    Status = error is null ? "applied" : "failed",
                    Error = error,
                });
            }
            catch (OperationCanceledException)
            {
                // Leave the journal consistent with what was already applied.
                throw;
            }
            catch (Exception ex)
            {
                failed++;
                warnings.Add($"{tweak.Name}: {ex.Message}");
                session.Record(new JournalEntry
                {
                    Timestamp = DateTimeOffset.Now,
                    TweakId = tweak.Id,
                    ActionJson = JsonSerializer.Serialize(action, ActionSerializerOptions),
                    Summary = tweak.Name,
                    Before = before,
                    Status = "failed",
                    Error = ex.Message,
                });
            }

            progress?.Report(new EngineProgress(tweak.Name, ++done, actions.Count));
        }

        _appx.Invalidate();

        return new ApplyResult(
            applied,
            failed,
            session.FilePath,
            restoreStatus,
            warnings,
            tweaks.Any(t => t.NeedsExplorerRestart),
            tweaks.Any(t => t.NeedsReboot));
    }

    /// <summary>Tweak ids this app changed at least once (vs. found already set).</summary>
    public HashSet<string> JournaledTweakIds()
    {
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var journal in _journals.ListJournals())
            {
                foreach (var entry in _journals.Read(journal).Where(x => x.Status == "applied"))
                {
                    ids.Add(entry.TweakId);
                }
            }
        }
        catch (Exception)
        {
            // History is optional; an unreadable journal only hides the label.
        }

        return ids;
    }

    /// <summary>Reverts one tweak using the newest journal entry for it.</summary>
    public async Task<RevertResult> RevertTweakAsync(TweakDefinition tweak, CancellationToken ct)
    {
        var entries = new List<JournalEntry>();
        foreach (var journal in _journals.ListJournals())
        {
            var found = _journals.Read(journal)
                .Where(x => x.Status == "applied" && string.Equals(x.TweakId, tweak.Id, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (found.Count > 0)
            {
                entries = found;
                break;
            }
        }

        if (entries.Count == 0)
        {
            var reset = 0;
            var problems = new List<string>();
            foreach (var action in tweak.Actions)
            {
                if (!action.Type.Equals("registry", StringComparison.OrdinalIgnoreCase) || action.Default is null)
                {
                    problems.Add($"{tweak.Name}: varsayılan değer tanımlı değil.");
                    continue;
                }

                try
                {
                    if (action.Default == "delete")
                    {
                        _registry.DeleteValue(action.Hive!, action.Path!, action.Name);
                    }
                    else
                    {
                        _registry.Write(action.Hive!, action.Path!, action.Name, action.Kind ?? "DWord", action.Default);
                    }

                    reset++;
                }
                catch (Exception ex)
                {
                    problems.Add($"{tweak.Name}: {ex.Message}");
                }
            }

            return new RevertResult(reset, problems.Count, problems);
        }

        var warnings = new List<string>();
        var reverted = 0;

        foreach (var entry in entries.AsEnumerable().Reverse())
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var action = JsonSerializer.Deserialize<TweakAction>(entry.ActionJson, ActionSerializerOptions);
                if (action is null)
                {
                    warnings.Add($"{tweak.Id}: kayıt okunamadı.");
                    continue;
                }

                var error = await _inspector.RevertAsync(action, entry.Before, ct).ConfigureAwait(false);
                if (error is null)
                {
                    reverted++;
                }
                else
                {
                    warnings.Add($"{tweak.Id}: {error}");
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                warnings.Add($"{tweak.Id}: {ex.Message}");
            }
        }

        _appx.Invalidate();
        return new RevertResult(reverted, warnings.Count, warnings);
    }

    public async Task<RevertResult> RevertAsync(string journalPath, IProgress<EngineProgress>? progress, CancellationToken ct)
    {
        var entries = _journals.Read(journalPath)
            .Where(e => e.Status == "applied")
            .Reverse()
            .ToList();

        var warnings = new List<string>();
        var reverted = 0;
        var failed = 0;
        var done = 0;

        foreach (var entry in entries)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                var action = JsonSerializer.Deserialize<TweakAction>(entry.ActionJson, ActionSerializerOptions)
                    ?? throw new InvalidOperationException("Journal kaydı okunamadı.");

                var error = await _inspector.RevertAsync(action, entry.Before, ct).ConfigureAwait(false);
                if (error is null)
                {
                    reverted++;
                }
                else
                {
                    failed++;
                    warnings.Add($"{entry.TweakId}: {error}");
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                failed++;
                warnings.Add($"{entry.TweakId}: {ex.Message}");
            }

            progress?.Report(new EngineProgress(entry.TweakId, ++done, entries.Count));
        }

        _appx.Invalidate();
        return new RevertResult(reverted, failed, warnings);
    }

    public async Task RestartExplorerAsync(CancellationToken ct)
    {
        await _process.RunAsync(
            WindowsTools.PowerShell,
            ["-NoProfile", "-NonInteractive", "-Command", "Stop-Process -Name explorer -Force -ErrorAction SilentlyContinue; Start-Process explorer.exe"],
            ct).ConfigureAwait(false);
    }

    private async Task<string> SafeDescribeAsync(TweakAction action, CancellationToken ct)
    {
        try
        {
            return await _inspector.DescribeAsync(action, ct).ConfigureAwait(false);
        }
        catch
        {
            return action.Type;
        }
    }
}
