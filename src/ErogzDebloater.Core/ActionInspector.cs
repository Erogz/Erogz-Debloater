using System.Security.Principal;
using System.Xml.Linq;

namespace ErogzDebloater.Core;

public static class Admin
{
    public static bool IsElevated
    {
        get
        {
            using var identity = WindowsIdentity.GetCurrent();
            return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
        }
    }
}

/// <summary>Reads, applies and reverts a single <see cref="TweakAction"/>.</summary>
internal sealed class ActionInspector(IRegistryProvider registry, IProcessRunner process, AppxService appx)
{
    private static readonly XNamespace TaskNamespace = "http://schemas.microsoft.com/windows/2004/02/mit/task";

    public async Task<bool?> DetectAsync(TweakAction action, CancellationToken ct) => action.Type.ToLowerInvariant() switch
    {
        "registry" => RegValueEquals(action, registry.Read(action.Hive!, action.Path!, action.Name)),
        "registry-delete" => !registry.Read(action.Hive!, action.Path!, action.Name).Exists,
        "service" => ReadStartValue(action.Service!) == StartNumber(action.StartType!),
        "task" => await IsTaskDisabledAsync(action.Task!, ct).ConfigureAwait(false),
        "appx" => await IsAppxRemovedAsync(action.Package!, ct).ConfigureAwait(false),
        _ => null,
    };

    /// <summary>Human readable "current → target" line for the dry-run plan.</summary>
    public async Task<string> DescribeAsync(TweakAction action, CancellationToken ct)
    {
        switch (action.Type.ToLowerInvariant())
        {
            case "registry":
            {
                var current = registry.Read(action.Hive!, action.Path!, action.Name);
                var before = current.Exists ? current.Data : "(yok)";
                return $"{action.Hive}\\{action.Path}\\{action.Name ?? "(varsayılan)"}: {before} → {action.Value}";
            }

            case "registry-delete":
            {
                var current = registry.Read(action.Hive!, action.Path!, action.Name);
                return current.Exists
                    ? $"{action.Hive}\\{action.Path}\\{action.Name ?? "(varsayılan)"}: {current.Data} → (silinir)"
                    : $"{action.Hive}\\{action.Path}\\{action.Name ?? "(varsayılan)"}: zaten yok";
            }

            case "service":
            {
                var current = ReadStartValue(action.Service!);
                return $"Servis {action.Service}: {StartName(current)} → {action.StartType}";
            }

            case "task":
            {
                var disabled = await IsTaskDisabledAsync(action.Task!, ct).ConfigureAwait(false);
                return disabled
                    ? $"Görev {action.Task}: zaten devre dışı"
                    : $"Görev {action.Task}: etkin → devre dışı";
            }

            case "appx":
            {
                var removed = await IsAppxRemovedAsync(action.Package!, ct).ConfigureAwait(false);
                return removed
                    ? $"Paket {action.Package}: zaten yok"
                    : $"Paket {action.Package}: kaldırılacak{(action.AllUsers ? " (tüm kullanıcılar)" : "")}";
            }

            case "command":
                return $"Komut: {action.Command} {action.Arguments}".TrimEnd();

            default:
                return $"Bilinmeyen işlem: {action.Type}";
        }
    }

    /// <summary>Captures the state needed to undo the action. Null means "cannot be undone".</summary>
    public async Task<string?> CaptureAsync(TweakAction action, CancellationToken ct)
    {
        switch (action.Type.ToLowerInvariant())
        {
            case "registry":
            case "registry-delete":
            {
                var current = registry.Read(action.Hive!, action.Path!, action.Name);
                return current.Exists ? $"exists|{current.Kind}|{current.Data}" : "missing";
            }

            case "service":
                return ReadStartValue(action.Service!).ToString();

            case "task":
                return await IsTaskDisabledAsync(action.Task!, ct).ConfigureAwait(false) ? "disabled" : "enabled";

            case "appx":
            {
                var locations = new List<string>();
                foreach (var package in AppxService.SplitPackages(action.Package!))
                {
                    var location = await appx.GetInstallLocationAsync(package, ct).ConfigureAwait(false);
                    if (!string.IsNullOrEmpty(location))
                    {
                        locations.Add(location);
                    }
                }

                return string.Join('\n', locations);
            }

            default:
                return null;
        }
    }

    public async Task<string?> ApplyAsync(TweakAction action, CancellationToken ct)
    {
        switch (action.Type.ToLowerInvariant())
        {
            case "registry":
                registry.Write(action.Hive!, action.Path!, action.Name, action.Kind ?? "DWord", action.Value!);
                return null;

            case "registry-delete":
                registry.DeleteValue(action.Hive!, action.Path!, action.Name);
                return null;

            case "service":
                registry.Write("HKLM", $@"SYSTEM\CurrentControlSet\Services\{action.Service}", "Start",
                    "DWord", StartNumber(action.StartType!).ToString());
                return null;

            case "task":
            {
                var result = await process.RunAsync(
                    WindowsTools.SystemExe("schtasks.exe"),
                    ["/Change", "/TN", action.Task!, "/DISABLE"],
                    ct).ConfigureAwait(false);
                return result.Ok ? null : result.Combined;
            }

            case "appx":
            {
                var errors = new List<string>();
                foreach (var package in AppxService.SplitPackages(action.Package!))
                {
                    var result = await appx.RemoveAsync(package, action.AllUsers, ct).ConfigureAwait(false);
                    if (!result.Ok)
                    {
                        errors.Add($"{package}: {result.Combined}");
                    }
                }

                appx.Invalidate();
                return errors.Count == 0 ? null : string.Join(" | ", errors);
            }

            case "command":
            {
                var result = await process.RunAsync(
                    WindowsTools.SystemExe(action.Command!),
                    SplitArguments(action.Arguments),
                    ct).ConfigureAwait(false);
                return result.Ok ? null : result.Combined;
            }

            default:
                return $"Bilinmeyen işlem: {action.Type}";
        }
    }

    public async Task<string?> RevertAsync(TweakAction action, string? before, CancellationToken ct)
    {
        switch (action.Type.ToLowerInvariant())
        {
            case "registry":
            case "registry-delete":
            {
                if (string.IsNullOrEmpty(before) || before == "missing")
                {
                    registry.DeleteValue(action.Hive!, action.Path!, action.Name);
                    return null;
                }

                var parts = before.Split('|', 3);
                if (parts.Length != 3 || parts[0] != "exists")
                {
                    return "Journal kaydı okunamadı.";
                }

                registry.Write(action.Hive!, action.Path!, action.Name, parts[1], parts[2]);
                return null;
            }

            case "service":
            {
                if (!int.TryParse(before, out var start))
                {
                    return "Journal kaydı okunamadı.";
                }

                registry.Write("HKLM", $@"SYSTEM\CurrentControlSet\Services\{action.Service}", "Start", "DWord", start.ToString());
                return null;
            }

            case "task":
            {
                var verb = before == "disabled" ? "/DISABLE" : "/ENABLE";
                var result = await process.RunAsync(
                    WindowsTools.SystemExe("schtasks.exe"),
                    ["/Change", "/TN", action.Task!, verb],
                    ct).ConfigureAwait(false);
                return result.Ok ? null : result.Combined;
            }

            case "appx":
            {
                var locations = (before ?? "").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (locations.Length == 0)
                {
                    return $"{action.Package}: kurulum dosyaları kayıtlı değil, Microsoft Store'dan yeniden kurulmalı.";
                }

                var errors = new List<string>();
                foreach (var location in locations)
                {
                    var manifest = Path.Combine(location, "AppxManifest.xml");
                    if (!File.Exists(manifest))
                    {
                        errors.Add($"{location}: AppxManifest.xml bulunamadı.");
                        continue;
                    }

                    var result = await appx.RegisterAsync(manifest, ct).ConfigureAwait(false);
                    if (!result.Ok)
                    {
                        errors.Add(result.Combined);
                    }
                }

                appx.Invalidate();
                return errors.Count == 0 ? null : string.Join(" | ", errors);
            }

            case "command":
            {
                if (string.IsNullOrWhiteSpace(action.RevertCommand))
                {
                    return "Bu işlem için geri alma komutu tanımlanmamış.";
                }

                var result = await process.RunAsync(
                    WindowsTools.SystemExe(action.RevertCommand),
                    SplitArguments(action.RevertArguments),
                    ct).ConfigureAwait(false);
                return result.Ok ? null : result.Combined;
            }

            default:
                return $"Bilinmeyen işlem: {action.Type}";
        }
    }

    private bool RegValueEquals(TweakAction action, RegValue current)
    {
        if (!current.Exists)
        {
            return false;
        }

        var expected = action.Value!;
        if (action.Kind is null || action.Kind.Equals("DWord", StringComparison.OrdinalIgnoreCase) ||
            action.Kind.Equals("QWord", StringComparison.OrdinalIgnoreCase))
        {
            return long.TryParse(current.Data, out var a) && long.TryParse(expected, out var b) && a == b;
        }

        return string.Equals(current.Data, expected, StringComparison.OrdinalIgnoreCase);
    }

    private int ReadStartValue(string service)
    {
        var value = registry.Read("HKLM", $@"SYSTEM\CurrentControlSet\Services\{service}", "Start");
        return value.Exists && int.TryParse(value.Data, out var start) ? start : -1;
    }

    private async Task<bool> IsTaskDisabledAsync(string taskPath, CancellationToken ct)
    {
        var result = await process.RunAsync(
            WindowsTools.SystemExe("schtasks.exe"),
            ["/Query", "/TN", taskPath, "/XML"],
            ct).ConfigureAwait(false);

        if (!result.Ok)
        {
            // Task does not exist: nothing left to disable.
            return true;
        }

        try
        {
            var document = XDocument.Parse(result.Output);
            var enabled = document.Root?
                .Element(TaskNamespace + "Settings")?
                .Element(TaskNamespace + "Enabled")?
                .Value;

            return enabled is not null && enabled.Equals("false", StringComparison.OrdinalIgnoreCase);
        }
        catch (System.Xml.XmlException)
        {
            return false;
        }
    }

    private async Task<bool> IsAppxRemovedAsync(string packages, CancellationToken ct)
    {
        var installed = await appx.GetInstalledNamesAsync(ct).ConfigureAwait(false);
        return AppxService.SplitPackages(packages).All(p => !installed.Contains(p));
    }

    private static string StartName(int value) => value switch
    {
        0 => "Boot",
        1 => "System",
        2 => "Automatic",
        3 => "Manual",
        4 => "Disabled",
        _ => "bilinmiyor",
    };

    private static int StartNumber(string startType) => startType.ToUpperInvariant() switch
    {
        "BOOT" => 0,
        "SYSTEM" => 1,
        "AUTOMATIC" => 2,
        "MANUAL" => 3,
        "DISABLED" => 4,
        _ => throw new ArgumentException($"Unknown start type: {startType}", nameof(startType)),
    };

    /// <summary>Space separated arguments, double quotes group a value.</summary>
    internal static IEnumerable<string> SplitArguments(string? arguments)
    {
        if (string.IsNullOrWhiteSpace(arguments))
        {
            yield break;
        }

        var current = new System.Text.StringBuilder();
        var quoted = false;
        foreach (var c in arguments)
        {
            if (c == '"')
            {
                quoted = !quoted;
                continue;
            }

            if (c == ' ' && !quoted)
            {
                if (current.Length > 0)
                {
                    yield return current.ToString();
                    current.Clear();
                }

                continue;
            }

            current.Append(c);
        }

        if (current.Length > 0)
        {
            yield return current.ToString();
        }
    }
}
