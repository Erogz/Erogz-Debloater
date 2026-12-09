using System.Text.Json;
using ErogzDebloater.Core;

namespace ErogzDebloater.App.Services;

/// <summary>Flat key/value strings loaded from <c>locales/{code}.json</c>, English as fallback.</summary>
public sealed class Localizer
{
    public static readonly (string Code, string Label)[] Languages =
    [
        ("en", "English"),
        ("tr", "Türkçe"),
        ("fr", "Français"),
        ("es", "Español"),
        ("de", "Deutsch"),
    ];

    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    private Dictionary<string, string> _strings = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, string> _fallback = new(StringComparer.OrdinalIgnoreCase);
    private readonly string _directory;

    public Localizer()
    {
        _directory = ResolveDirectory();
        _fallback = Load("en");
        Language = Normalize(AppSettings.Current.Language);
        _strings = Language == "en" ? _fallback : LoadOrFallback(Language);
    }

    public static Localizer Instance { get; } = new();

    public string Language { get; private set; }

    public event EventHandler? LanguageChanged;

    public string this[string key] => Get(key);

    public string Get(string key) =>
        _strings.TryGetValue(key, out var value) ? value
        : _fallback.TryGetValue(key, out var fallback) ? fallback
        : key;

    public string Format(string key, params object?[] args)
    {
        try
        {
            return string.Format(Get(key), args);
        }
        catch (FormatException)
        {
            return Get(key);
        }
    }

    public bool Has(string key) => _strings.ContainsKey(key) || _fallback.ContainsKey(key);

    public string TweakName(TweakDefinition tweak) => Get($"tweak.{tweak.Id}.name") is var name && name != $"tweak.{tweak.Id}.name"
        ? name
        : tweak.Name;

    public string TweakDescription(TweakDefinition tweak) => Optional($"tweak.{tweak.Id}.desc") ?? tweak.Description ?? "";

    public string TweakNote(TweakDefinition tweak) => Optional($"tweak.{tweak.Id}.note") ?? tweak.Note ?? "";

    public string? Optional(string key) =>
        _strings.TryGetValue(key, out var value) ? value
        : _fallback.TryGetValue(key, out var fallback) ? fallback
        : null;

    public void SetLanguage(string code)
    {
        code = Normalize(code);
        if (code == Language)
        {
            return;
        }

        Language = code;
        _strings = code == "en" ? _fallback : LoadOrFallback(code);
        AppSettings.Current.Language = code;
        AppSettings.Current.Save();
        LanguageChanged?.Invoke(this, EventArgs.Empty);
    }

    public static string Normalize(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            var culture = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            return Languages.Any(l => l.Code == culture) ? culture : "en";
        }

        code = code.ToLowerInvariant();
        return Languages.Any(l => l.Code == code) ? code : "en";
    }

    private Dictionary<string, string> LoadOrFallback(string code)
    {
        var loaded = Load(code);
        if (loaded.Count == 0)
        {
            return _fallback;
        }

        foreach (var (key, value) in _fallback)
        {
            loaded.TryAdd(key, value);
        }

        return loaded;
    }

    private Dictionary<string, string> Load(string code)
    {
        var path = Path.Combine(_directory, $"{code}.json");
        try
        {
            if (!File.Exists(path))
            {
                return [];
            }

            return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path), Options)
                   ?? [];
        }
        catch (Exception)
        {
            return [];
        }
    }

    private static string ResolveDirectory()
    {
        var candidate = Path.Combine(AppContext.BaseDirectory, "locales");
        if (Directory.Exists(candidate))
        {
            return candidate;
        }

        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var nested = Path.Combine(directory.FullName, "locales");
            if (Directory.Exists(nested))
            {
                return nested;
            }

            directory = directory.Parent;
        }

        return candidate;
    }
}
