using System.Text.Json;
using System.Text.Json.Serialization;

namespace ErogzDebloater.App.Services;

public sealed class AppSettings
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private static readonly Lazy<AppSettings> Lazy = new(Load);

    public static AppSettings Current => Lazy.Value;

    [JsonIgnore]
    public static string Directory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ErogzDebloater");

    [JsonIgnore]
    public static string FilePath => Path.Combine(Directory, "settings.json");

    public string Language { get; set; } = "";

    public string Theme { get; set; } = "system";

    public bool CreateRestorePoint { get; set; } = true;

    public bool ExportRegistry { get; set; } = true;

    public DateTimeOffset LastUpdateCheck { get; set; }

    public string? LatestVersion { get; set; }

    public string? LatestUrl { get; set; }

    /// <summary>The version the update banner was already shown for, so it shows once.</summary>
    public string? NotifiedUpdateVersion { get; set; }

    public void Save()
    {
        try
        {
            System.IO.Directory.CreateDirectory(Directory);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, Options));
        }
        catch (Exception)
        {
            // Settings are nice to have; never block the app on a write failure.
        }
    }

    private static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath), Options) ?? new AppSettings();
            }
        }
        catch (Exception)
        {
            // Corrupt settings fall back to defaults.
        }

        return new AppSettings();
    }
}
