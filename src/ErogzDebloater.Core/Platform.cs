using System.Diagnostics;
using Microsoft.Win32;

namespace ErogzDebloater.Core;

/// <summary>A registry value as the string form used by the catalog.</summary>
public sealed record RegValue(bool Exists, string? Kind, string? Data)
{
    public static readonly RegValue Missing = new(false, null, null);
}

public interface IRegistryProvider
{
    RegValue Read(string hive, string path, string? name);
    void Write(string hive, string path, string? name, string kind, string data);
    void DeleteValue(string hive, string path, string? name);
}

public sealed class WindowsRegistryProvider : IRegistryProvider
{
    public RegValue Read(string hive, string path, string? name)
    {
        using var baseKey = RegistryKey.OpenBaseKey(ParseHive(hive), RegistryView.Registry64);
        using var key = baseKey.OpenSubKey(path, writable: false);
        if (key is null)
        {
            return RegValue.Missing;
        }

        var valueName = string.IsNullOrEmpty(name) ? null : name;
        var value = key.GetValue(valueName, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
        if (value is null)
        {
            return RegValue.Missing;
        }

        var kind = key.GetValueKind(valueName);
        return new RegValue(true, kind.ToString(), Format(value, kind));
    }

    public void Write(string hive, string path, string? name, string kind, string data)
    {
        using var baseKey = RegistryKey.OpenBaseKey(ParseHive(hive), RegistryView.Registry64);
        using var key = baseKey.CreateSubKey(path, writable: true)
            ?? throw new InvalidOperationException($"Registry key could not be opened for writing: {hive}\\{path}");

        var valueName = string.IsNullOrEmpty(name) ? null : name;
        var valueKind = ParseKind(kind);
        key.SetValue(valueName, ParseData(data, valueKind), valueKind);
    }

    public void DeleteValue(string hive, string path, string? name)
    {
        using var baseKey = RegistryKey.OpenBaseKey(ParseHive(hive), RegistryView.Registry64);
        using var key = baseKey.OpenSubKey(path, writable: true);
        key?.DeleteValue(string.IsNullOrEmpty(name) ? "" : name, throwOnMissingValue: false);
    }

    public static RegistryHive ParseHive(string hive) => hive.ToUpperInvariant() switch
    {
        "HKLM" or "HKEY_LOCAL_MACHINE" => RegistryHive.LocalMachine,
        "HKCU" or "HKEY_CURRENT_USER" => RegistryHive.CurrentUser,
        "HKCR" or "HKEY_CLASSES_ROOT" => RegistryHive.ClassesRoot,
        "HKU" or "HKEY_USERS" => RegistryHive.Users,
        _ => throw new ArgumentException($"Unknown registry hive: {hive}", nameof(hive)),
    };

    private static RegistryValueKind ParseKind(string? kind) => (kind ?? "DWord").ToUpperInvariant() switch
    {
        "DWORD" => RegistryValueKind.DWord,
        "QWORD" => RegistryValueKind.QWord,
        "STRING" => RegistryValueKind.String,
        "EXPANDSTRING" => RegistryValueKind.ExpandString,
        "MULTISTRING" => RegistryValueKind.MultiString,
        "BINARY" => RegistryValueKind.Binary,
        _ => throw new ArgumentException($"Unknown registry value kind: {kind}", nameof(kind)),
    };

    private static object ParseData(string data, RegistryValueKind kind) => kind switch
    {
        RegistryValueKind.DWord => unchecked((int)long.Parse(data)),
        RegistryValueKind.QWord => long.Parse(data),
        RegistryValueKind.MultiString => data.Split('\n'),
        RegistryValueKind.Binary => Convert.FromHexString(data.Replace(" ", "", StringComparison.Ordinal)),
        _ => data,
    };

    private static string Format(object value, RegistryValueKind kind) => kind switch
    {
        RegistryValueKind.DWord => ((int)value).ToString(),
        RegistryValueKind.QWord => ((long)value).ToString(),
        RegistryValueKind.Binary => Convert.ToHexString((byte[])value),
        RegistryValueKind.MultiString => string.Join('\n', (string[])value),
        _ => value.ToString() ?? "",
    };
}

public sealed record ProcessResult(int ExitCode, string Output, string Error)
{
    public bool Ok => ExitCode == 0;
    public string Combined => string.IsNullOrWhiteSpace(Error) ? Output : $"{Output}\n{Error}".Trim();
}

public interface IProcessRunner
{
    Task<ProcessResult> RunAsync(string fileName, IEnumerable<string> arguments, CancellationToken ct);
}

public sealed class ProcessRunner : IProcessRunner
{
    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(10);

    public async Task<ProcessResult> RunAsync(string fileName, IEnumerable<string> arguments, CancellationToken ct)
    {
        var startInfo = new ProcessStartInfo(fileName)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        foreach (var argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"Could not start {fileName}");

        var stdout = process.StandardOutput.ReadToEndAsync(ct);
        var stderr = process.StandardError.ReadToEndAsync(ct);

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(Timeout);

        try
        {
            await process.WaitForExitAsync(timeout.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch (InvalidOperationException)
            {
                // Process already exited.
            }

            throw;
        }

        return new ProcessResult(process.ExitCode, await stdout.ConfigureAwait(false), await stderr.ConfigureAwait(false));
    }
}

public static class WindowsTools
{
    public static string SystemExe(string fileName) => System.IO.Path.Combine(Environment.SystemDirectory, fileName);

    public static string PowerShell => System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.Windows),
        "System32", "WindowsPowerShell", "v1.0", "powershell.exe");

    public static string RegExe => SystemExe("reg.exe");

    /// <summary>Every executable a JSON catalog is allowed to run.</summary>
    public static readonly IReadOnlySet<string> CommandWhitelist = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "reg.exe", "sc.exe", "schtasks.exe", "powercfg.exe", "dism.exe", "netsh.exe", "bcdedit.exe", "takeown.exe", "icacls.exe",
    };
}
