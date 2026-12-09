namespace ErogzDebloater.Core;

/// <summary>Restore point + registry export taken before the first change of a run.</summary>
public sealed class BackupService(IProcessRunner process)
{
    /// <summary>System Protection is off on most Win11 machines; a failure here is reported, not fatal.</summary>
    public async Task<(bool Created, string Status)> TryCreateRestorePointAsync(CancellationToken ct)
    {
        // System Protection is off on many machines, and Windows skips a second
        // checkpoint within 24 hours. Enable protection and lift the frequency
        // for this one call, then put the previous value back.
        var script = """
            $ErrorActionPreference = 'Stop'
            $drive = "$env:SystemDrive\"
            $key = 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\SystemRestore'
            $had = $false
            $old = 0

            try {
                $current = Get-ItemProperty -Path $key -Name SystemRestorePointCreationFrequency -ErrorAction Stop
                $old = [int]$current.SystemRestorePointCreationFrequency
                $had = $true
            } catch { }

            try {
                Enable-ComputerRestore -Drive $drive -ErrorAction Stop
            } catch {
                # Checkpoint-Computer below reports the real reason when this fails.
            }

            New-ItemProperty -Path $key -Name SystemRestorePointCreationFrequency -Value 0 -PropertyType DWord -Force | Out-Null
            try {
                Checkpoint-Computer -Description 'Erogz Debloater' -RestorePointType MODIFY_SETTINGS -ErrorAction Stop
            } finally {
                if ($had) {
                    New-ItemProperty -Path $key -Name SystemRestorePointCreationFrequency -Value $old -PropertyType DWord -Force | Out-Null
                } else {
                    Remove-ItemProperty -Path $key -Name SystemRestorePointCreationFrequency -ErrorAction SilentlyContinue
                }
            }

            'Restore point created.'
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
