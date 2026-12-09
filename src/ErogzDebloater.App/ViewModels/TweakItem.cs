using ErogzDebloater.App.Services;
using ErogzDebloater.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

namespace ErogzDebloater.App.ViewModels;

public sealed class TweakItem : Observable
{
    private static readonly SolidColorBrush AppliedBrush = Brush(0x3F, 0xB9, 0x7A);
    private static readonly SolidColorBrush IdleBrush = Brush(0x8A, 0x8F, 0x98);
    private static readonly SolidColorBrush AccentBorder = Brush(0x1F, 0x6F, 0xEB);
    private static readonly SolidColorBrush RestBorder = Brush(0x80, 0x80, 0x80, 0x3A);

    private bool _isSelected;
    private bool _isExpanded;
    private bool _weApplied = true;
    private TweakState _state = TweakState.Unknown;

    public TweakItem(TweakDefinition definition) => Definition = definition;

    private static Localizer L => Localizer.Instance;

    public TweakDefinition Definition { get; }

    public string Id => Definition.Id;

    public string Name => L.TweakName(Definition);

    public string Description => L.TweakDescription(Definition);

    public string Finding => L.Optional($"tweak.{Id}.finding") ?? Definition.Finding ?? "";

    public string RiskExplain => Definition.Risk switch
    {
        TweakRisk.Caution => L["risk.explain.caution"],
        TweakRisk.Risky => L["risk.explain.risky"],
        _ => L["risk.explain.safe"],
    };

    public Visibility RiskExplainVisibility => Definition.Risk == TweakRisk.Safe ? Visibility.Collapsed : Visibility.Visible;

    public string Note => L.TweakNote(Definition);

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (!CanSelect)
            {
                value = false;
            }

            if (Set(ref _isSelected, value))
            {
                Raise(nameof(CardBorderBrush));
            }
        }
    }

    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (Set(ref _isExpanded, value))
            {
                Raise(nameof(DetailsVisibility));
                Raise(nameof(ExpandGlyph));
                Raise(nameof(ExpandTooltip));
            }
        }
    }

    public Visibility DetailsVisibility => _isExpanded ? Visibility.Visible : Visibility.Collapsed;

    public string ExpandGlyph => _isExpanded ? "\uE70E" : "\uE70D";

    public string ExpandTooltip => _isExpanded ? L["detail.collapse"] : L["detail.expand"];

    public Brush CardBorderBrush => _isSelected ? AccentBorder : RestBorder;

    private ImageSource? _icon;
    private bool _iconResolved;

    /// <summary>App logo from Assets/Apps, when the tweak ships one.</summary>
    public ImageSource? IconSource
    {
        get
        {
            if (!_iconResolved)
            {
                _iconResolved = true;
                if (!string.IsNullOrWhiteSpace(Definition.Icon))
                {
                    var path = Path.Combine(AppContext.BaseDirectory, "Assets", "Apps", Definition.Icon);
                    if (File.Exists(path))
                    {
                        _icon = new BitmapImage(new Uri(path));
                    }
                }
            }

            return _icon;
        }
    }

    public Visibility IconVisibility => IconSource is null ? Visibility.Collapsed : Visibility.Visible;

    private ResearchEntry? Research => ResearchCatalog.Find(Id);

    public Visibility VerifiedVisibility => Research is null ? Visibility.Collapsed : Visibility.Visible;

    public string VerifiedText => Research is { } research
        ? L.Format("research.verified", research.Verified.ToString("yyyy-MM-dd"))
        : "";

    public Uri? SourceUri => Research is { } research &&
                             Uri.TryCreate(research.Source, UriKind.Absolute, out var uri) &&
                             (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
        ? uri
        : null;

    public Visibility SourceLinkVisibility => SourceUri is null ? Visibility.Collapsed : Visibility.Visible;

    public string SourceLabel => L["research.source"];

    public string SourceNoteText => Research is { } research ? research.Source.Split('#')[0] : "";

    public Visibility SourceNoteVisibility => SourceUri is null && Research is not null
        ? Visibility.Visible
        : Visibility.Collapsed;

    public Visibility StaleVisibility => Research is { } research &&
                                         (DateTime.Today - research.Verified.ToDateTime(TimeOnly.MinValue)).TotalDays > 365
        ? Visibility.Visible
        : Visibility.Collapsed;

    public string StaleText => L["research.stale"];

    public TweakState State
    {
        get => _state;
        set
        {
            var wasApplied = _state == TweakState.Applied;
            if (!Set(ref _state, value))
            {
                return;
            }

            if (value == TweakState.Applied)
            {
                IsSelected = false;
            }
            else if (wasApplied && !CanSelect)
            {
                IsSelected = false;
            }

            Raise(nameof(StateText));
            Raise(nameof(StateBrush));
            Raise(nameof(IsApplied));
            Raise(nameof(CanSelect));
            Raise(nameof(RevertVisibility));
            Raise(nameof(DetailsVisibility));
        }
    }

    public bool IsApplied => _state == TweakState.Applied;

    /// <summary>Update profiles are modes: one radio group, one active choice.</summary>
    public bool IsUpdateProfile => Id.StartsWith("updates.", StringComparison.OrdinalIgnoreCase);

    public Visibility CheckVisibility => IsUpdateProfile ? Visibility.Collapsed : Visibility.Visible;

    public Visibility RadioVisibility => IsUpdateProfile ? Visibility.Visible : Visibility.Collapsed;

    public string SelectionGroup => IsUpdateProfile ? "UpdateProfiles" : "";

    public bool WeApplied
    {
        get => _weApplied;
        set
        {
            if (Set(ref _weApplied, value))
            {
                Raise(nameof(StateText));
            }
        }
    }

    /// <summary>An already applied tweak needs no selection.</summary>
    public bool CanSelect => _state != TweakState.Applied;

    public Visibility RevertVisibility => _state == TweakState.Applied ? Visibility.Visible : Visibility.Collapsed;

    public string RevertLabel => L["tweak.revert"];

    public string StateText => _state switch
    {
        TweakState.Applied => _weApplied ? L["state.applied"] : L["state.appliedExternal"],
        TweakState.NotApplied => Definition.Preference
            ? L["state.preference"]
            : Definition.Experimental
                ? L["state.experimental"]
                : Definition.Recommended ? L["state.recommended"] : L["state.conditional"],
        _ => L["state.unknown"],
    };

    private string _changePreview = "";

    public string ChangePreview
    {
        get => _changePreview;
        set
        {
            if (Set(ref _changePreview, value))
            {
                Raise(nameof(ChangePreviewVisibility));
            }
        }
    }

    public Visibility ChangePreviewVisibility =>
        string.IsNullOrEmpty(_changePreview) ? Visibility.Collapsed : Visibility.Visible;

    public SolidColorBrush StateBrush => _state == TweakState.Applied ? AppliedBrush : IdleBrush;

    public string RiskLabel => Definition.Risk switch
    {
        TweakRisk.Caution => L["risk.caution"],
        TweakRisk.Risky => L["risk.risky"],
        _ => L["risk.safe"],
    };

    public Visibility CautionVisibility => Definition.Risk == TweakRisk.Caution ? Visibility.Visible : Visibility.Collapsed;

    public Visibility RiskyVisibility => Definition.Risk == TweakRisk.Risky ? Visibility.Visible : Visibility.Collapsed;

    public Visibility RecommendedVisibility => Definition.Recommended ? Visibility.Visible : Visibility.Collapsed;

    public string RecommendedLabel => L["badge.recommended"];

    public Visibility PreferenceVisibility => Definition.Preference ? Visibility.Visible : Visibility.Collapsed;

    public string PreferenceLabel => L["badge.preference"];

    public Visibility ExperimentalVisibility => Definition.Experimental ? Visibility.Visible : Visibility.Collapsed;

    public string ExperimentalLabel => L["badge.experimental"];

    public string WhyNotText => Definition.Recommended
        ? ""
        : Definition.Preference
            ? L["reason.preference"]
            : Definition.Experimental
                ? L["reason.experimental"]
                : Definition.Risk == TweakRisk.Risky ? "" : L["reason.conditional"];

    public Visibility WhyNotVisibility => string.IsNullOrEmpty(WhyNotText) ? Visibility.Collapsed : Visibility.Visible;

    public string EvidenceText => Definition.Evidence switch
    {
        EvidenceLevel.Doc => L["research.evidence.doc"],
        EvidenceLevel.Mechanism => L["research.evidence.mechanism"],
        EvidenceLevel.Community => L["research.evidence.community"],
        _ => L["research.evidence.none"],
    };

    public string ResearchHeader => L["research.title"];

    public string WhyHeader => L["detail.why"];

    public string EvidenceLine => $"{L["research.evidence"]}: {EvidenceText}";

    public string VerdictLine => $"{L["research.verdict"]}: {VerdictText}";

    public string VerdictText => Definition.Recommended
        ? L["research.verdict.recommended"]
        : Definition.Risk == TweakRisk.Risky
            ? L["research.verdict.security"]
            : Definition.Note is not null || Definition.Evidence == EvidenceLevel.Community
                ? L["research.verdict.conditional"]
                : L["research.verdict.notRecommended"];

    public string ScopeText => Definition.Actions.Count == 1
        ? L["detail.scopeOne"]
        : L.Format("detail.scope", Definition.Actions.Count);

    public Visibility NoteVisibility => string.IsNullOrWhiteSpace(Note) ? Visibility.Collapsed : Visibility.Visible;

    public Visibility RestartVisibility => Definition.Restart is null ? Visibility.Collapsed : Visibility.Visible;

    public string RestartLabel => Definition.Restart?.ToLowerInvariant() switch
    {
        "explorer" => L["restart.explorer"],
        "reboot" => L["restart.reboot"],
        _ => "",
    };

    /// <summary>Re-reads every localized string after a language change.</summary>
    public void RefreshLocalization()
    {
        Raise(nameof(Name));
        Raise(nameof(Description));
        Raise(nameof(Finding));
        Raise(nameof(RiskExplain));
        Raise(nameof(RiskExplainVisibility));
        Raise(nameof(WhyHeader));
        Raise(nameof(Note));
        Raise(nameof(NoteVisibility));
        Raise(nameof(RiskLabel));
        Raise(nameof(StateText));
        Raise(nameof(RestartLabel));
        Raise(nameof(RecommendedLabel));
        Raise(nameof(PreferenceLabel));
        Raise(nameof(ExperimentalLabel));
        Raise(nameof(WhyNotText));
        Raise(nameof(WhyNotVisibility));
        Raise(nameof(RevertLabel));
        Raise(nameof(ChangePreview));
        Raise(nameof(EvidenceText));
        Raise(nameof(VerdictText));
        Raise(nameof(EvidenceLine));
        Raise(nameof(VerdictLine));
        Raise(nameof(ResearchHeader));
        Raise(nameof(ScopeText));
        Raise(nameof(ExpandTooltip));
    }

    private static SolidColorBrush Brush(byte r, byte g, byte b, byte a = 0xFF) =>
        new(Windows.UI.Color.FromArgb(a, r, g, b));
}
