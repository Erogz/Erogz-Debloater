namespace ErogzDebloater.Core;

public enum TweakCategory
{
    Privacy,
    System,
    Updates,
    Apps,
    Forced,
    Explorer,
    Search,
    Gaming,
    Advanced,
}

public enum TweakRisk
{
    /// <summary>No meaningful downside.</summary>
    Safe,

    /// <summary>Changes behaviour or looks the user may miss.</summary>
    Caution,

    /// <summary>Weakens a security boundary. Opt-in only.</summary>
    Risky,
}

public enum TweakState
{
    /// <summary>The change cannot be detected (command based tweaks).</summary>
    Unknown,

    NotApplied,

    Applied,
}

/// <summary>How strong the public evidence for a tweak is.</summary>
public enum EvidenceLevel
{
    /// <summary>No evidence found either way.</summary>
    None,

    /// <summary>Widely repeated advice, never measured.</summary>
    Community,

    /// <summary>Documented/observable behaviour, no published benchmark.</summary>
    Mechanism,

    /// <summary>Stated by first-party Microsoft documentation.</summary>
    Doc,
}

/// <summary>One reversible change in the catalog.</summary>
public sealed class TweakDefinition
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string? Description { get; init; }

    /// <summary>Why this tweak is worth applying, in one sentence.</summary>
    public string? Finding { get; init; }

    /// <summary>Extra warning shown in the UI, e.g. what breaks.</summary>
    public string? Note { get; init; }

    /// <summary>File name under Assets/Apps shown next to the name, when present.</summary>
    public string? Icon { get; init; }

    public TweakCategory Category { get; init; }
    public TweakRisk Risk { get; init; }

    /// <summary>Research supports applying this to most Windows 11 machines.</summary>
    public bool Recommended { get; init; }

    public EvidenceLevel Evidence { get; init; }

    /// <summary>Personal taste, no measurable gain: never recommended.</summary>
    public bool Preference { get; init; }

    /// <summary>No reliable public measurement yet.</summary>
    public bool Experimental { get; init; }

    /// <summary>"explorer" or "reboot" when the change needs a restart to show.</summary>
    public string? Restart { get; init; }

    /// <summary>Optional read-only probe for command tweaks, where the applied state cannot be read directly.</summary>
    public TweakAction? Detect { get; init; }

    public List<TweakAction> Actions { get; init; } = [];

    public bool NeedsExplorerRestart => string.Equals(Restart, "explorer", StringComparison.OrdinalIgnoreCase);
    public bool NeedsReboot => string.Equals(Restart, "reboot", StringComparison.OrdinalIgnoreCase);

    public override string ToString() => $"{Id} ({Name})";
}

/// <summary>
/// Flat action model so the JSON catalog stays readable. Only the fields for
/// <see cref="Type"/> are used.
/// </summary>
public sealed class TweakAction
{
    /// <summary>registry | service | task | appx | command</summary>
    public string Type { get; init; } = "";

    // registry / service
    public string? Hive { get; init; }
    public string? Path { get; init; }
    public string? Name { get; init; }
    public string? Kind { get; init; }
    public string? Value { get; init; }

    /// <summary>Windows default for this value; "delete" removes it. Null = unknown.</summary>
    public string? Default { get; init; }

    // service
    public string? Service { get; init; }
    public string? StartType { get; init; }

    // task
    public string? Task { get; init; }

    // appx
    public string? Package { get; init; }
    public bool AllUsers { get; init; }

    // command
    public string? Command { get; init; }
    public string? Arguments { get; init; }
    public string? RevertCommand { get; init; }
    public string? RevertArguments { get; init; }
}

public sealed class TweakCatalogException(string message) : Exception(message);

/// <summary>What the app will do for one action, read-only.</summary>
public sealed record PlanLine(string TweakId, string TweakName, string Change, TweakRisk Risk);

public sealed record ApplyOptions
{
    public bool CreateRestorePoint { get; init; } = true;
    public bool ExportRegistry { get; init; } = true;
}

public sealed record ApplyResult(
    int AppliedActions,
    int FailedActions,
    string? JournalPath,
    string? RestorePointStatus,
    IReadOnlyList<string> Warnings,
    bool NeedsExplorerRestart,
    bool NeedsReboot);

public sealed record RevertResult(int RevertedActions, int FailedActions, IReadOnlyList<string> Warnings);

public sealed record RestorePointInfo(int Sequence, DateTimeOffset Created, string Description)
{
    public string Label => $"{Created.LocalDateTime:yyyy-MM-dd HH:mm}  {Description}";
}

public sealed record RegistryBackupInfo(string Path, DateTimeOffset Created, string Label);

public sealed record EngineProgress(string Message, int Done, int Total);
