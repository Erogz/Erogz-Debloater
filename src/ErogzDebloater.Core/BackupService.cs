namespace ErogzDebloater.Core;

/// <summary>Restore point + registry export taken before the first change of a run.</summary>
public sealed class BackupService(IProcessRunner process)
{
    /// <summary>System Protection is off on most Win11 machines; a failure here is reported, not fatal.</summary>
    public async Task<(bool Created, string Status)> TryCreateRestorePointAsync(CancellationToken ct)
    {
        var script = """
            $ErrorActionPreference = 'Stop'
            Checkpoint-Computer -Description 'Erogz Debloater' -RestorePointType MODIFY_SETTINGS
            """;

        ProcessResult result;
        try
        {
            result = await process.RunAsync(
                WindowsTools.PowerShell,
                ["-NoProfile", "-NonInteractive", "-Command", script],
                ct).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            return (false, $"Restore point could not be created: {ex.Message}");
        }

        return result.Ok
            ? (true, "Restore point created.")
            : (false, $"Restore point could not be created: {Short(result.Combined)}");
    }

    /// <summary>Exports every distinct registry key the run will touch. Returns the exported files.</summary>
    public async Task<IReadOnlyList<string>> ExportRegistryKeysAsync(
        IEnumerable<TweakAction> actions,
        string sessionDirectory,
        CancellationToken ct)
    {
        var keys = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var action in actions)
        {
            if (action.Type.Equals("registry", StringComparison.OrdinalIgnoreCase) && action is { Hive: not null, Path: not null })
            {
                keys.Add($"{action.Hive}\\{action.Path}");
            }
        }

        if (keys.Count == 0)
        {
            return [];
        }

        Directory.CreateDirectory(sessionDirectory);
        var exports = new List<string>();
        var index = 0;
        foreach (var key in keys)
        {
            var file = Path.Combine(sessionDirectory, $"reg-{index++:D3}.reg");
            var result = await process.RunAsync(
                WindowsTools.RegExe,
                ["export", key, file, "/y"],
                ct).ConfigureAwait(false);

            // A missing key means there is nothing to restore.
            if (result.Ok && File.Exists(file))
            {
                exports.Add(file);
            }
        }

        return exports;
    }

    private static string Short(string text) =>
        text.Length > 200 ? text[..200] + "..." : text.Replace('\n', ' ').Trim();
}
