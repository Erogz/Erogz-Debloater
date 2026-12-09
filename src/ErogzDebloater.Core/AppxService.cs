namespace ErogzDebloater.Core;

/// <summary>Appx/Store package operations, batched so detection does one PowerShell call.</summary>
public sealed class AppxService(IProcessRunner process)
{
    private IReadOnlySet<string>? _installedCache;

    public async Task<IReadOnlySet<string>> GetInstalledNamesAsync(CancellationToken ct)
    {
        if (_installedCache is not null)
        {
            return _installedCache;
        }

        var result = await process.RunAsync(
            WindowsTools.PowerShell,
            ["-NoProfile", "-NonInteractive", "-Command", "Get-AppxPackage | Select-Object -ExpandProperty Name"],
            ct).ConfigureAwait(false);

        if (!result.Ok)
        {
            throw new InvalidOperationException($"Appx list could not be read: {result.Combined}");
        }

        _installedCache = result.Output
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return _installedCache;
    }

    public void Invalidate() => _installedCache = null;

    public static IEnumerable<string> SplitPackages(string packages) =>
        packages.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public async Task<string?> GetInstallLocationAsync(string package, CancellationToken ct)
    {
        var result = await process.RunAsync(
            WindowsTools.PowerShell,
            [
                "-NoProfile", "-NonInteractive", "-Command",
                $"Get-AppxPackage -Name '{Escape(package)}' | Select-Object -First 1 -ExpandProperty InstallLocation",
            ],
            ct).ConfigureAwait(false);

        var location = result.Output.Trim();
        return result.Ok && location.Length > 0 ? location : null;
    }

    public Task<ProcessResult> RemoveAsync(string package, bool allUsers, CancellationToken ct)
    {
        // Package names are validated by the catalog (letters, digits, . _ -), so single quoting is safe.
        var script = $"$ErrorActionPreference = 'SilentlyContinue'\n" +
                     $"Get-AppxPackage -Name '{Escape(package)}' | Remove-AppxPackage -ErrorAction SilentlyContinue\n";

        if (allUsers)
        {
            script +=
                $"Get-AppxPackage -AllUsers -Name '{Escape(package)}' | Remove-AppxPackage -AllUsers -ErrorAction SilentlyContinue\n" +
                $"Get-AppxProvisionedPackage -Online | Where-Object DisplayName -eq '{Escape(package)}' | Remove-AppxProvisionedPackage -Online -ErrorAction SilentlyContinue\n";
        }

        return process.RunAsync(
            WindowsTools.PowerShell,
            ["-NoProfile", "-NonInteractive", "-Command", script],
            ct);
    }

    public Task<ProcessResult> RegisterAsync(string manifestPath, CancellationToken ct) =>
        process.RunAsync(
            WindowsTools.PowerShell,
            [
                "-NoProfile", "-NonInteractive", "-Command",
                $"$ErrorActionPreference = 'Stop'; Add-AppxPackage -Register '{Escape(manifestPath)}' -DisableDevelopmentMode",
            ],
            ct);

    private static string Escape(string value) => value.Replace("'", "''", StringComparison.Ordinal);
}
