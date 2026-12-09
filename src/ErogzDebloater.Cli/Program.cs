using System.Reflection;
using ErogzDebloater.Core;

return await Cli.RunAsync(args);

internal static class Cli
{
    public static async Task<int> RunAsync(string[] args)
    {
        if (args.Length == 0 || args[0] is "-h" or "--help" or "help")
        {
            PrintHelp();
            return 0;
        }

        if (args[0] is "--version" or "version" or "-v")
        {
            Console.WriteLine(Assembly.GetExecutingAssembly().GetName().Version?.ToString(3));
            return 0;
        }

        var command = args[0].ToLowerInvariant();
        var rest = args[1..];

        try
        {
            return command switch
            {
                "list" => List(rest),
                "status" => await StatusAsync(rest),
                "plan" => await PlanAsync(rest),
                "apply" => await ApplyAsync(rest),
                "revert" => await RevertAsync(rest),
                "journals" => Journals(),
                _ => Unknown(command),
            };
        }
        catch (TweakCatalogException ex)
        {
            Console.Error.WriteLine($"Katalog hatası: {ex.Message}");
            return 1;
        }
        catch (OperationCanceledException)
        {
            Console.Error.WriteLine("İptal edildi.");
            return 130;
        }
    }

    private static int List(string[] args)
    {
        var catalog = TweakCatalog.LoadDefault();
        var category = Option(args, "--category");
        var risk = Option(args, "--risk");

        var tweaks = catalog.Tweaks.AsEnumerable();
        if (category is not null)
        {
            tweaks = tweaks.Where(t => t.Category.ToString().Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        if (risk is not null)
        {
            tweaks = tweaks.Where(t => t.Risk.ToString().Equals(risk, StringComparison.OrdinalIgnoreCase));
        }

        foreach (var group in tweaks.GroupBy(t => t.Category))
        {
            Console.WriteLine();
            Console.WriteLine($"[{group.Key}]");
            foreach (var tweak in group)
            {
                var flag = tweak.Risk == TweakRisk.Safe ? " " : "!";
                Console.WriteLine($"  {flag} {tweak.Id,-38} {tweak.Name}");
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Toplam {catalog.Tweaks.Count} tweak. (! = dikkat/güvenlik riski)");
        return 0;
    }

    private static async Task<int> StatusAsync(string[] args)
    {
        var engine = TweakEngine.CreateDefault();
        var tweaks = Select(args, engine, allowEmpty: true);
        Console.WriteLine($"{tweaks.Count} tweak denetleniyor...");

        var states = await engine.DetectAllAsync(tweaks, null, CancellationToken.None);
        var applied = states.Count(s => s.Value == TweakState.Applied);
        foreach (var state in states.Where(s => s.Value == TweakState.Applied))
        {
            Console.WriteLine($"  ✓ {state.Key}");
        }

        Console.WriteLine();
        Console.WriteLine($"Uygulanmış: {applied}/{states.Count}");
        return 0;
    }

    private static async Task<int> PlanAsync(string[] args)
    {
        var engine = TweakEngine.CreateDefault();
        var tweaks = Select(args, engine, allowEmpty: false);
        var plan = await engine.PlanAsync(tweaks, CancellationToken.None);

        foreach (var line in plan)
        {
            var flag = line.Risk switch
            {
                TweakRisk.Safe => " ",
                TweakRisk.Caution => "!",
                _ => "X",
            };
            Console.WriteLine($"{flag} {line.TweakName}");
            Console.WriteLine($"    {line.Change}");
        }

        Console.WriteLine();
        Console.WriteLine($"Plan: {tweaks.Count} tweak, {plan.Count} işlem. Hiçbir şey değiştirilmedi.");
        return 0;
    }

    private static async Task<int> ApplyAsync(string[] args)
    {
        if (!Admin.IsElevated)
        {
            Console.Error.WriteLine("Bu komut yönetici yetkisi gerektirir. Terminali 'Yönetici olarak çalıştır' ile açın.");
            return 2;
        }

        var engine = TweakEngine.CreateDefault();
        var tweaks = Select(args, engine, allowEmpty: false);
        var plan = await engine.PlanAsync(tweaks, CancellationToken.None);

        Console.WriteLine($"Uygulanacak: {tweaks.Count} tweak, {plan.Count} işlem");
        foreach (var line in plan.Where(l => l.Risk != TweakRisk.Safe))
        {
            Console.WriteLine($"  ! {line.TweakName}: {line.Change}");
        }

        if (!HasFlag(args, "--yes"))
        {
            if (Console.IsInputRedirected)
            {
                Console.Error.WriteLine("Onay için --yes gerekli.");
                return 2;
            }

            Console.Write("Devam edilsin mi? [e/H] ");
            var answer = Console.ReadLine();
            if (!string.Equals(answer?.Trim(), "e", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("İptal edildi.");
                return 0;
            }
        }

        var progress = new Progress<EngineProgress>(p => Console.WriteLine($"  [{p.Done}/{p.Total}] {p.Message}"));
        var result = await engine.ApplyAsync(
            tweaks,
            new ApplyOptions
            {
                CreateRestorePoint = !HasFlag(args, "--no-restore-point"),
                ExportRegistry = !HasFlag(args, "--no-backup"),
            },
            progress,
            CancellationToken.None);

        Console.WriteLine();
        Console.WriteLine($"Uygulandı: {result.AppliedActions}, başarısız: {result.FailedActions}");
        Console.WriteLine($"Geri alma günlüğü: {result.JournalPath}");
        if (result.RestorePointStatus is not null)
        {
            Console.WriteLine($"Geri yükleme noktası: {result.RestorePointStatus}");
        }

        foreach (var warning in result.Warnings)
        {
            Console.WriteLine($"  ! {warning}");
        }

        if (result.NeedsExplorerRestart)
        {
            Console.WriteLine("İpucu: değişiklikleri görmek için Explorer'ı yeniden başlatın.");
        }

        if (result.NeedsReboot)
        {
            Console.WriteLine("İpucu: bazı değişiklikler için yeniden başlatma gerekir.");
        }

        return result.FailedActions == 0 ? 0 : 1;
    }

    private static async Task<int> RevertAsync(string[] args)
    {
        if (!Admin.IsElevated)
        {
            Console.Error.WriteLine("Geri alma yönetici yetkisi gerektirir.");
            return 2;
        }

        var journals = JournalStore.CreateDefault();
        var journalPath = HasFlag(args, "--latest")
            ? journals.LatestJournal()
            : Positional(args).FirstOrDefault();

        if (journalPath is null)
        {
            Console.Error.WriteLine("Geri alınacak günlük bulunamadı. 'erogz journals' ile listeye bakın.");
            return 2;
        }

        var engine = TweakEngine.CreateDefault();
        var progress = new Progress<EngineProgress>(p => Console.WriteLine($"  [{p.Done}/{p.Total}] {p.Message}"));
        var result = await engine.RevertAsync(journalPath, progress, CancellationToken.None);

        Console.WriteLine($"Geri alındı: {result.RevertedActions}, başarısız: {result.FailedActions}");
        foreach (var warning in result.Warnings)
        {
            Console.WriteLine($"  ! {warning}");
        }

        return result.FailedActions == 0 ? 0 : 1;
    }

    private static int Journals()
    {
        var store = JournalStore.CreateDefault();
        var journals = store.ListJournals();
        if (journals.Count == 0)
        {
            Console.WriteLine("Günlük yok.");
            return 0;
        }

        foreach (var journal in journals)
        {
            Console.WriteLine($"{File.GetLastWriteTime(journal):yyyy-MM-dd HH:mm}  {journal}");
        }

        return 0;
    }

    private static List<TweakDefinition> Select(string[] args, TweakEngine engine, bool allowEmpty)
    {
        var category = Option(args, "--category");
        var ids = Positional(args).ToHashSet(StringComparer.OrdinalIgnoreCase);

        IEnumerable<TweakDefinition> selected = engine.Tweaks;
        if (HasFlag(args, "--safe"))
        {
            selected = selected.Where(t => t.Risk == TweakRisk.Safe);
        }

        if (category is not null)
        {
            selected = selected.Where(t => t.Category.ToString().Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        if (ids.Count > 0)
        {
            selected = selected.Where(t => ids.Contains(t.Id));
            var missing = ids.Except(engine.Tweaks.Select(t => t.Id), StringComparer.OrdinalIgnoreCase).ToList();
            if (missing.Count > 0)
            {
                throw new TweakCatalogException($"Bilinmeyen tweak: {string.Join(", ", missing)}");
            }
        }

        var list = selected.ToList();
        if (list.Count == 0 && !allowEmpty)
        {
            throw new TweakCatalogException("Seçim boş. Tweak id'leri veya --all / --safe kullanın.");
        }

        return list;
    }

    private static string? Option(string[] args, string name)
    {
        var index = Array.IndexOf(args, name);
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
    }

    private static readonly HashSet<string> ValueOptions = new(StringComparer.OrdinalIgnoreCase)
    {
        "--category", "--risk",
    };

    /// <summary>Arguments that are not flags or option values.</summary>
    private static List<string> Positional(string[] args)
    {
        var values = new List<string>();
        for (var i = 0; i < args.Length; i++)
        {
            if (args[i].StartsWith("--", StringComparison.Ordinal))
            {
                if (ValueOptions.Contains(args[i]))
                {
                    i++;
                }

                continue;
            }

            values.Add(args[i]);
        }

        return values;
    }

    private static bool HasFlag(string[] args, string flag) => Array.IndexOf(args, flag) >= 0;

    private static int Unknown(string command)
    {
        Console.Error.WriteLine($"Bilinmeyen komut: {command}");
        PrintHelp();
        return 2;
    }

    private static void PrintHelp()
    {
        Console.WriteLine("""
            Erogz Debloater CLI

              erogz list    [--category Privacy] [--risk Safe]
              erogz status  [--category X | --safe | id...]
              erogz plan    (--all | --safe | --category X | id...)
              erogz apply   (--all | --safe | --category X | id...) [--yes] [--no-restore-point] [--no-backup]
              erogz revert  <journal-dosyası> | --latest
              erogz journals
              erogz --version

            Kategoriler: Privacy, System, Apps, Explorer, Search, Gaming, Advanced
            Katalog:     tweaks/*.json
            Günlükler:   %LOCALAPPDATA%\ErogzDebloater\journals
            """);
    }
}
