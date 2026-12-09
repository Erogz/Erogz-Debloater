using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ErogzDebloater.Core;

public sealed record JournalEntry
{
    public DateTimeOffset Timestamp { get; init; }
    public string TweakId { get; init; } = "";
    public string ActionJson { get; init; } = "";
    public string Summary { get; init; } = "";
    public string? Before { get; init; }
    public string? After { get; init; }
    public string Status { get; init; } = "";
    public string? Error { get; init; }
}

public sealed record JournalSessionInfo
{
    public DateTimeOffset Started { get; init; }
    public string Machine { get; init; } = "";
    public string User { get; init; } = "";
    public string OsVersion { get; init; } = "";
    public IReadOnlyList<string> TweakIds { get; init; } = [];
    public string? RestorePoint { get; init; }
    public IReadOnlyList<string> RegistryBackups { get; init; } = [];
}

/// <summary>One append-only undo journal per apply run. Written line by line so a crash still leaves usable data.</summary>
public sealed class JournalStore(string rootDirectory)
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public string RootDirectory { get; } = rootDirectory;

    public static JournalStore CreateDefault() => new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ErogzDebloater"));

    public JournalSession Begin(JournalSessionInfo info)
    {
        var journalsDirectory = Path.Combine(RootDirectory, "journals");
        Directory.CreateDirectory(journalsDirectory);

        var stamp = info.Started.ToString("yyyyMMdd-HHmmss");
        var path = Path.Combine(journalsDirectory, $"apply-{stamp}.jsonl");
        var suffix = 1;
        while (File.Exists(path))
        {
            path = Path.Combine(journalsDirectory, $"apply-{stamp}-{suffix++}.jsonl");
        }

        File.WriteAllText(Path.ChangeExtension(path, ".meta.json"), JsonSerializer.Serialize(info, SerializerOptions));
        return new JournalSession(path);
    }

    public IReadOnlyList<JournalEntry> Read(string journalPath)
    {
        if (!File.Exists(journalPath))
        {
            throw new FileNotFoundException("Journal not found", journalPath);
        }

        var entries = new List<JournalEntry>();
        foreach (var line in File.ReadLines(journalPath))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var entry = JsonSerializer.Deserialize<JournalEntry>(line, SerializerOptions);
            if (entry is not null)
            {
                entries.Add(entry);
            }
        }

        return entries;
    }

    public IReadOnlyList<string> ListJournals()
    {
        var journalsDirectory = Path.Combine(RootDirectory, "journals");
        return Directory.Exists(journalsDirectory)
            ? Directory.GetFiles(journalsDirectory, "apply-*.jsonl").OrderDescending(StringComparer.Ordinal).ToList()
            : [];
    }

    public string? LatestJournal()
    {
        var journals = ListJournals();
        return journals.Count > 0 ? journals[0] : null;
    }
}

public sealed class JournalSession(string filePath) : IDisposable
{
    private readonly StreamWriter _writer = new(filePath, append: true, Encoding.UTF8) { AutoFlush = true };
    private bool _disposed;

    public string FilePath { get; } = filePath;

    public void Record(JournalEntry entry)
    {
        _writer.WriteLine(JsonSerializer.Serialize(entry, JournalStoreOptions.Value));
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _writer.Dispose();
    }

    private static readonly Lazy<JsonSerializerOptions> JournalStoreOptions = new(() => new JsonSerializerOptions
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    });
}
