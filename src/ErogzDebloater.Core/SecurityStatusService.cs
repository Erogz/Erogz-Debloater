using System.Text.Json;

namespace ErogzDebloater.Core;

public sealed record SecurityStatus(
    bool? DefenderEnabled,
    bool? RealTimeProtection,
    bool? TamperProtection,
    IReadOnlyList<string> ThirdPartyAntivirus);

/// <summary>
/// Read-only view of the antivirus state. The app never disables Defender:
/// Windows blocks that, and installing another antivirus is the supported path.
/// </summary>
public sealed class SecurityStatusService(IProcessRunner process)
{
    public async Task<SecurityStatus?> ReadAsync(CancellationToken ct = default)
    {
        const string script = """
            $ErrorActionPreference = 'SilentlyContinue'
            $mp = Get-MpComputerStatus
            $third = @(Get-CimInstance -Namespace root/SecurityCenter2 -ClassName AntiVirusProduct |
                Where-Object { $_.displayName -notlike '*Windows Defender*' -and $_.displayName -notlike '*Microsoft Defender*' } |
                Select-Object -ExpandProperty displayName)
            [pscustomobject]@{
                defender = if ($mp) { [bool]$mp.AntivirusEnabled } else { $null }
                realtime = if ($mp) { [bool]$mp.RealTimeProtectionEnabled } else { $null }
                tamper = if ($mp) { [bool]$mp.IsTamperProtected } else { $null }
                thirdParty = $third
            } | ConvertTo-Json -Compress
            """;

        try
        {
            var result = await process.RunAsync(
                WindowsTools.PowerShell,
                ["-NoProfile", "-NonInteractive", "-Command", script],
                ct).ConfigureAwait(false);

            if (!result.Ok || string.IsNullOrWhiteSpace(result.Output))
            {
                return null;
            }

            using var document = JsonDocument.Parse(result.Output.Trim());
            var root = document.RootElement;

            bool? ReadBool(string name) =>
                root.TryGetProperty(name, out var value) &&
                value.ValueKind is JsonValueKind.True or JsonValueKind.False
                    ? value.GetBoolean()
                    : null;

            var thirdParty = new List<string>();
            if (root.TryGetProperty("thirdParty", out var array) && array.ValueKind == JsonValueKind.Array)
            {
                foreach (var entry in array.EnumerateArray())
                {
                    if (entry.GetString() is { Length: > 0 } name)
                    {
                        thirdParty.Add(name);
                    }
                }
            }

            return new SecurityStatus(
                ReadBool("defender"),
                ReadBool("realtime"),
                ReadBool("tamper"),
                thirdParty);
        }
        catch (Exception)
        {
            return null;
        }
    }
}
