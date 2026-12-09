using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace ErogzDebloater.Core;

/// <summary>Loads and validates <c>tweaks/*.json</c>.</summary>
public sealed partial class TweakCatalog
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        AllowTrailingCommas = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        Converters = { new JsonStringEnumConverter() },
    };

    private TweakCatalog(IReadOnlyList<TweakDefinition> tweaks, string sourceDirectory)
    {
        Tweaks = tweaks;
        SourceDirectory = sourceDirectory;
    }

    public IReadOnlyList<TweakDefinition> Tweaks { get; }

    public string SourceDirectory { get; }

    public static TweakCatalog LoadDefault()
    {
        var loaded = Load(AppContext.BaseDirectory);
        if (loaded.Tweaks.Count > 0)
        {
            return loaded;
        }

        // dotnet run / tests: walk up until a tweaks folder shows up.
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "tweaks");
            if (Directory.Exists(candidate))
            {
                loaded = Load(candidate);
                if (loaded.Tweaks.Count > 0)
                {
                    return loaded;
                }
            }

            directory = directory.Parent;
        }

        throw new TweakCatalogException($"No tweak catalog found next to the executable or in a parent folder.");
    }

    public static TweakCatalog Load(string directory)
    {
        var tweaksDirectory = Path.Combine(directory, "tweaks");
        var searchDirectory = Directory.Exists(tweaksDirectory) ? tweaksDirectory : directory;

        if (!Directory.Exists(searchDirectory))
        {
            return new TweakCatalog([], searchDirectory);
        }

        var tweaks = new List<TweakDefinition>();
        foreach (var file in Directory.EnumerateFiles(searchDirectory, "*.json").Order(StringComparer.OrdinalIgnoreCase))
        {
            if (string.Equals(Path.GetFileName(file), "profiles.json", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            FileDocument? document;
            try
            {
                document = JsonSerializer.Deserialize<FileDocument>(File.ReadAllText(file), SerializerOptions);
            }
            catch (JsonException ex)
            {
                throw new TweakCatalogException($"{Path.GetFileName(file)} is not valid JSON: {ex.Message}");
            }

            foreach (var tweak in document?.Tweaks ?? [])
            {
                Validate(tweak, Path.GetFileName(file));
                tweaks.Add(tweak);
            }
        }

        var duplicate = tweaks.GroupBy(t => t.Id, StringComparer.OrdinalIgnoreCase).FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
        {
            throw new TweakCatalogException($"Duplicate tweak id: {duplicate.Key}");
        }

        return new TweakCatalog(tweaks, searchDirectory);
    }

    private static void Validate(TweakDefinition tweak, string file)
    {
        if (string.IsNullOrWhiteSpace(tweak.Id) || !IdPattern().IsMatch(tweak.Id))
        {
            throw new TweakCatalogException($"{file}: invalid tweak id '{tweak.Id}'");
        }

        if (string.IsNullOrWhiteSpace(tweak.Name))
        {
            throw new TweakCatalogException($"{file}: tweak '{tweak.Id}' has no name");
        }

        if (tweak.Actions.Count == 0)
        {
            throw new TweakCatalogException($"{file}: tweak '{tweak.Id}' has no actions");
        }

        foreach (var action in tweak.Actions)
        {
            ValidateAction(action, tweak, file);
        }

        if (tweak.Detect is not null)
        {
            ValidateAction(tweak.Detect, tweak, file);
        }
    }

    private static void ValidateAction(TweakAction action, TweakDefinition tweak, string file)
    {
        switch (action.Type.ToLowerInvariant())
        {
            case "registry":
                Require(action.Hive, "hive", tweak.Id);
                Require(action.Path, "path", tweak.Id);
                if (action.Value is null)
                {
                    throw new TweakCatalogException($"{file}: tweak '{tweak.Id}' registry action is missing 'value'");
                }

                break;

            case "registry-delete":
                Require(action.Hive, "hive", tweak.Id);
                Require(action.Path, "path", tweak.Id);
                Require(action.Name, "name", tweak.Id);
                break;

            case "service":
                Require(action.Service, "service", tweak.Id);
                Require(action.StartType, "startType", tweak.Id);
                if (!StartTypePattern().IsMatch(action.StartType!))
                {
                    throw new TweakCatalogException($"{file}: tweak '{tweak.Id}' has an invalid startType '{action.StartType}'");
                }

                break;

            case "task":
                Require(action.Task, "task", tweak.Id);
                break;

            case "appx":
                Require(action.Package, "package", tweak.Id);
                if (!PackagePattern().IsMatch(action.Package!))
                {
                    throw new TweakCatalogException($"{file}: tweak '{tweak.Id}' has an invalid package name '{action.Package}'");
                }

                break;

            case "command":
                Require(action.Command, "command", tweak.Id);
                if (!WindowsTools.CommandWhitelist.Contains(action.Command!))
                {
                    throw new TweakCatalogException($"{file}: tweak '{tweak.Id}' runs a command that is not whitelisted '{action.Command}'");
                }

                break;

            default:
                throw new TweakCatalogException($"{file}: tweak '{tweak.Id}' has an unknown action type '{action.Type}'");
        }
    }

    private static void Require(string? value, string field, string tweakId)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new TweakCatalogException($"Tweak '{tweakId}' is missing '{field}'");
        }
    }

    [GeneratedRegex(@"^[a-z0-9]+(\.[a-z0-9-]+)+$")]
    private static partial Regex IdPattern();

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9._-]*(,\s*[A-Za-z0-9][A-Za-z0-9._-]*)*$")]
    private static partial Regex PackagePattern();

    [GeneratedRegex(@"^(Disabled|Manual|Automatic|Boot|System)$", RegexOptions.IgnoreCase)]
    private static partial Regex StartTypePattern();

    private sealed class FileDocument
    {
        public List<TweakDefinition>? Tweaks { get; init; }
    }
}
