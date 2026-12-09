using System.Collections.ObjectModel;
using ErogzDebloater.App.Services;
using ErogzDebloater.Core;
using Microsoft.UI.Xaml;

namespace ErogzDebloater.App.ViewModels;

public sealed record ApplyOutcome(ApplyResult Result, int TweakCount, int PackageActions, TimeSpan Duration);

public sealed record PlanPreview(string Text, int TweakCount, int LineCount, bool HasRisky, IReadOnlyList<string> Notes);

public sealed record RunItem(string Path, string Label);

public sealed class CategoryInfo(string tag, string glyph)
{
    public string Tag { get; } = tag;
    public string Glyph { get; } = glyph;

    private static Services.Localizer L => Services.Localizer.Instance;

    public string Title => Tag == "All" ? L["nav.all"] : L[$"cat.{Tag.ToLowerInvariant()}.title"];

    public string Subtitle => Tag == "All" ? L["cat.all.subtitle"] : L[$"cat.{Tag.ToLowerInvariant()}.subtitle"];
}

public sealed class MainViewModel : Observable
{
    public static readonly CategoryInfo[] CategoryList =
    [
        new("Privacy", "\uE72E"),
        new("System", "\uE770"),
        new("Updates", "\uE895"),
        new("Apps", "\uE8F1"),
        new("Forced", "\uE733"),
        new("Explorer", "\uE8B7"),
        new("Search", "\uE721"),
        new("Gaming", "\uE7FC"),
        new("Advanced", "\uE7BA"),
    ];

    private static readonly CategoryInfo AllCategory = new("All", "\uE71D");

    private readonly TweakEngine? _engine;
    private readonly List<TweakItem> _all = [];
    private readonly List<TweakItem> _selected = [];

    private CategoryInfo _category = AllCategory;
    private string _searchText = "";
    private string _statusText = "";
    private string _listFilter = "all";
    private double _progressPercent;
    private bool _progressIndeterminate = true;
    private bool _isBusy;
    private bool _isElevated;
    private bool _pendingExpanded = true;
    private bool _prefExpanded = true;
    private bool _expExpanded;
    private bool _appliedExpanded;

    private readonly HashSet<string> _driftIds = new(StringComparer.OrdinalIgnoreCase);
    private bool _showDriftOnly;
    private bool _driftDismissed;
    private bool _normalizingProfiles;

    public MainViewModel()
    {
        try
        {
            _engine = TweakEngine.CreateDefault();
            foreach (var tweak in _engine.Tweaks
                         .OrderBy(t => CategoryIndex(t.Category))
                         .ThenBy(t => Localizer.Instance.TweakName(t), StringComparer.CurrentCulture))
            {
                var item = new TweakItem(tweak);
                item.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == nameof(TweakItem.IsSelected))
                    {
                        NormalizeUpdateProfiles(item);
                        SyncSelection();
                    }
                };

                _all.Add(item);
            }
        }
        catch (Exception ex)
        {
            StartupError = ex.Message;
        }

        _isElevated = Admin.IsElevated;
        ApplyFilter();
    }

    private static Localizer L => Localizer.Instance;

    public string? StartupError { get; }

    public int TweakCount => _all.Count;

    public ObservableCollection<TweakItem> PendingTweaks { get; } = [];

    public ObservableCollection<TweakItem> PreferenceTweaks { get; } = [];

    public ObservableCollection<TweakItem> ExperimentalTweaks { get; } = [];

    public ObservableCollection<TweakItem> AppliedTweaks { get; } = [];

    private readonly List<TweakItem> _filtered = [];

    public Visibility PendingVisibility => PendingTweaks.Count > 0 ? Visibility.Visible : Visibility.Collapsed;

    public Visibility AppliedVisibility => AppliedTweaks.Count > 0 ? Visibility.Visible : Visibility.Collapsed;

    public Visibility EmptyVisibility => _filtered.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

    public Visibility PendingItemsVisibility => _pendingExpanded ? Visibility.Visible : Visibility.Collapsed;

    public Visibility AppliedItemsVisibility => _appliedExpanded ? Visibility.Visible : Visibility.Collapsed;

    public string PendingChevron => _pendingExpanded ? "\uE70E" : "\uE70D";

    public string AppliedChevron => _appliedExpanded ? "\uE70E" : "\uE70D";

    public void TogglePending()
    {
        _pendingExpanded = !_pendingExpanded;
        Raise(nameof(PendingItemsVisibility));
        Raise(nameof(PendingChevron));
    }

    public void ToggleApplied()
    {
        _appliedExpanded = !_appliedExpanded;
        Raise(nameof(AppliedItemsVisibility));
        Raise(nameof(AppliedChevron));
    }

    public string PendingCountText => PendingTweaks.Count.ToString();

    public string AppliedCountText => AppliedTweaks.Count.ToString();

    public Visibility PreferenceVisibility => PreferenceTweaks.Count > 0 ? Visibility.Visible : Visibility.Collapsed;

    public Visibility ExperimentalVisibility => ExperimentalTweaks.Count > 0 ? Visibility.Visible : Visibility.Collapsed;

    public Visibility PrefItemsVisibility => _prefExpanded ? Visibility.Visible : Visibility.Collapsed;

    public Visibility ExpItemsVisibility => _expExpanded ? Visibility.Visible : Visibility.Collapsed;

    public string PrefChevron => _prefExpanded ? "\uE70E" : "\uE70D";

    public string ExpChevron => _expExpanded ? "\uE70E" : "\uE70D";

    public string PreferenceGroupTitle => L["group.preferences"];

    public string ExperimentalGroupTitle => L["group.experimental"];

    public string PreferenceCountText => PreferenceTweaks.Count.ToString();

    public string ExperimentalCountText => ExperimentalTweaks.Count.ToString();

    public void TogglePreference()
    {
        _prefExpanded = !_prefExpanded;
        Raise(nameof(PrefItemsVisibility));
        Raise(nameof(PrefChevron));
    }

    public void ToggleExperimental()
    {
        _expExpanded = !_expExpanded;
        Raise(nameof(ExpItemsVisibility));
        Raise(nameof(ExpChevron));
    }

    public string PendingGroupTitle => L["group.pending"];

    public string AppliedGroupTitle => L["group.applied"];

    public string EmptyTitle => L["empty.title"];

    public string EmptyBody => L["empty.body"];

    public string PageTitle => _category.Title;

    public string PageSubtitle => _category.Subtitle;

    public string CategoryGlyph => _category.Glyph;

    public int DriftCount => _driftIds.Count;

    public bool IsDriftFiltered => _showDriftOnly;

    public Visibility DriftBarVisibility =>
        _driftIds.Count > 0 && !_driftDismissed ? Visibility.Visible : Visibility.Collapsed;

    public string DriftTitle => _showDriftOnly ? L["drift.filteredTitle"] : L.Format("drift.title", _driftIds.Count);

    public string DriftMessage => L["drift.message"];

    public string DriftActionText => _showDriftOnly ? L["drift.showAll"] : L["drift.show"];

    /// <summary>Finds tweaks we applied before that are no longer active. Windows puts apps back after updates.</summary>
    public void RefreshDrift()
    {
        _driftIds.Clear();

        try
        {
            var store = JournalStore.CreateDefault();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var path in store.ListJournals())
            {
                IReadOnlyList<JournalEntry> entries;
                try
                {
                    entries = store.Read(path);
                }
                catch (Exception)
                {
                    continue;
                }

                foreach (var entry in entries)
                {
                    if (!string.Equals(entry.Status, "applied", StringComparison.OrdinalIgnoreCase) ||
                        string.IsNullOrEmpty(entry.TweakId) ||
                        !seen.Add(entry.TweakId))
                    {
                        continue;
                    }

                    var item = _all.FirstOrDefault(i => i.Id.Equals(entry.TweakId, StringComparison.OrdinalIgnoreCase));
                    if (item is not null && item.State == TweakState.NotApplied)
                    {
                        _driftIds.Add(entry.TweakId);
                    }
                }
            }
        }
        catch (Exception)
        {
            // Journals are a convenience; a missing or locked folder is not fatal.
        }

        RaiseDrift();
    }

    public void ShowDrift()
    {
        SetCategory("All");
        _listFilter = "all";
        _showDriftOnly = true;
        _driftDismissed = false;
        ApplyFilter();
        RaiseDrift();
    }

    public void ClearDriftFilter()
    {
        _showDriftOnly = false;
        ApplyFilter();
        RaiseDrift();
    }

    public void DismissDrift()
    {
        _driftDismissed = true;
        RaiseDrift();
    }

    private void RaiseDrift()
    {
        Raise(nameof(DriftCount));
        Raise(nameof(DriftBarVisibility));
        Raise(nameof(DriftTitle));
        Raise(nameof(DriftMessage));
        Raise(nameof(DriftActionText));
        Raise(nameof(IsDriftFiltered));
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (Set(ref _searchText, value))
            {
                ApplyFilter();
            }
        }
    }

    public string StatusText
    {
        get => _statusText;
        private set => Set(ref _statusText, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (Set(ref _isBusy, value))
            {
                if (value)
                {
                    ProgressIndeterminate = true;
                    ProgressPercent = 0;
                }

                Raise(nameof(BusyVisibility));
                Raise(nameof(ApplyButtonText));
                Raise(nameof(CanApply));
            }
        }
    }

    public double ProgressPercent
    {
        get => _progressPercent;
        private set => Set(ref _progressPercent, value);
    }

    public bool ProgressIndeterminate
    {
        get => _progressIndeterminate;
        private set => Set(ref _progressIndeterminate, value);
    }

    private void SetProgress(int done, int total)
    {
        ProgressIndeterminate = total <= 0;
        ProgressPercent = total <= 0 ? 0 : Math.Clamp(done * 100.0 / total, 0, 100);
    }

    public bool IsElevated
    {
        get => _isElevated;
        private set
        {
            if (Set(ref _isElevated, value))
            {
                Raise(nameof(AdminBannerVisibility));
            }
        }
    }

    public Visibility BusyVisibility => _isBusy ? Visibility.Visible : Visibility.Collapsed;

    public Visibility AdminBannerVisibility => _isElevated ? Visibility.Collapsed : Visibility.Visible;

    public string VisibleCountText => L.Format("toolbar.count", _filtered.Count);

    public int SelectedCount => _selected.Count;

    public string SelectionSummary => _selected.Count == 0
        ? L["summary.none"]
        : L.Format("summary.selected", _selected.Count);

    public string ApplyButtonText => _isBusy
        ? L["apply.working"]
        : _selected.Count == 0 ? L["apply.button"] : L.Format("apply.buttonCount", _selected.Count);

    public string PlanButtonText => _selected.Count == 0
        ? L["plan.button"]
        : L.Format("plan.buttonCount", _selected.Count);

    public bool CanApply => _selected.Count > 0 && !_isBusy && _isElevated && _engine is not null;

    public bool CanUndo
    {
        get
        {
            try
            {
                return JournalStore.CreateDefault().LatestJournal() is not null;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }

    public string LastRunText
    {
        get
        {
            try
            {
                var journal = JournalStore.CreateDefault().LatestJournal();
                if (journal is null)
                {
                    return L["journal.none"];
                }

                var entries = File.ReadLines(journal).Count();
                return L.Format("journal.last", $"{Path.GetFileName(journal)} · {entries}");
            }
            catch (Exception)
            {
                return L["journal.none"];
            }
        }
    }

    public async Task<string?> RefreshPreviewAsync(TweakItem item, CancellationToken ct = default)
    {
        if (_engine is null)
        {
            return null;
        }

        var plan = await _engine.PlanAsync(new[] { item.Definition }, ct);
        item.ChangePreview = plan.Count > 0 ? plan[0].Change : "";
        return item.ChangePreview;
    }

    public async Task<string> RevertTweakAsync(TweakItem item, CancellationToken ct = default)
    {
        if (_engine is null)
        {
            return "";
        }

        IsBusy = true;
        StatusText = L["revert.running"];
        try
        {
            var result = await _engine.RevertTweakAsync(item.Definition, ct);
            ApplyStates(await _engine.DetectAllAsync(_all.Select(i => i.Definition).ToList(), null, ct));
            Raise(nameof(CanUndo));
            Raise(nameof(LastRunText));
            return result.FailedActions == 0
                ? L.Format("tweak.revertDone", item.Name)
                : string.Join(Environment.NewLine, result.Warnings);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public ObservableCollection<RunItem> Runs { get; } = [];

    public void RefreshRuns()
    {
        Runs.Clear();
        try
        {
            foreach (var file in JournalStore.CreateDefault().ListJournals().Take(10))
            {
                var count = File.ReadLines(file).Count();
                var name = Path.GetFileNameWithoutExtension(file).Replace("apply-", "");
                var label = name.Length >= 15 && DateTime.TryParseExact(
                        name[..15], "yyyyMMdd-HHmmss", System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out var stamp)
                    ? $"{stamp:dd.MM.yyyy HH:mm} · {count}"
                    : $"{name} · {count}";
                Runs.Add(new RunItem(file, label));
            }
        }
        catch (Exception)
        {
            // History is optional; never block the page.
        }
    }

    public async Task<string> RevertRunAsync(string journalPath, CancellationToken ct = default)
    {
        if (_engine is null)
        {
            return "";
        }

        IsBusy = true;
        StatusText = L["revert.running"];
        try
        {
            var result = await _engine.RevertAsync(journalPath, null, ct);
            ApplyStates(await _engine.DetectAllAsync(_all.Select(i => i.Definition).ToList(), null, ct));
            Raise(nameof(CanUndo));
            Raise(nameof(LastRunText));
            return L.Format("revert.result", result.RevertedActions, result.FailedActions);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public string LatestJournalText
    {
        get
        {
            var journal = JournalStore.CreateDefault().LatestJournal();
            return journal is null
                ? L["journal.none"]
                : L.Format("journal.last", Path.GetFileName(journal));
        }
    }

    /// <summary>One line summary of the newest run, used as the impact report in Settings.</summary>
    public string LastRunReport
    {
        get
        {
            try
            {
                var store = JournalStore.CreateDefault();
                var journal = store.LatestJournal();
                if (journal is null)
                {
                    return L["journal.none"];
                }

                var entries = store.Read(journal);
                var applied = entries.Where(e => e.Status == "applied").ToList();
                if (applied.Count == 0)
                {
                    return L["journal.none"];
                }

                var tweaks = applied.Select(e => e.TweakId).Distinct(StringComparer.OrdinalIgnoreCase).Count();
                var start = applied.Min(e => e.Timestamp);
                var end = applied.Max(e => e.Timestamp);
                var seconds = Math.Max(0, (end - start).TotalSeconds);

                var name = Path.GetFileNameWithoutExtension(journal).Replace("apply-", "");
                var label = name.Length >= 15 && DateTime.TryParseExact(
                        name[..15], "yyyyMMdd-HHmmss", System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out var stamp)
                    ? $"{stamp:dd.MM.yyyy HH:mm}"
                    : name;

                return L.Format("settings.lastRunReport", label, tweaks, applied.Count, seconds.ToString("0.#"));
            }
            catch (Exception)
            {
                return L["journal.none"];
            }
        }
    }

    public void SetCategory(string tag)
    {
        _category = CategoryList.FirstOrDefault(c => c.Tag == tag) ?? AllCategory;
        _showDriftOnly = false;
        Raise(nameof(PageTitle));
        Raise(nameof(PageSubtitle));
        Raise(nameof(CategoryGlyph));
        ApplyFilter();
    }

    public void SetFilter(string filter)
    {
        _listFilter = filter;
        ApplyFilter();
    }

    public void RefreshLocalization()
    {
        foreach (var item in _all)
        {
            item.RefreshLocalization();
        }

        Raise(nameof(PageTitle));
        Raise(nameof(PageSubtitle));
        Raise(nameof(VisibleCountText));
        Raise(nameof(SelectionSummary));
        Raise(nameof(ApplyButtonText));
        Raise(nameof(PlanButtonText));
        Raise(nameof(LatestJournalText));
        Raise(nameof(LastRunText));

        // Re-sort visible cards so the localized names stay alphabetical.
        RebuildAllOrder();
        ApplyFilter();
    }

    private void RebuildAllOrder()
    {
        var ordered = _all
            .OrderBy(i => CategoryIndex(i.Definition.Category))
            .ThenBy(i => i.Name, StringComparer.CurrentCulture)
            .ToList();

        _all.Clear();
        _all.AddRange(ordered);
    }

    public void SelectRecommended()
    {
        foreach (var item in PendingTweaks)
        {
            item.IsSelected = item.Definition.Recommended && item.Definition.Risk == TweakRisk.Safe;
        }

        SyncSelection();
    }

    public void SelectAllVisible()
    {
        foreach (var item in PendingTweaks)
        {
            item.IsSelected = item.Definition.Risk != TweakRisk.Risky && !IsUpdateProfile(item.Definition);
        }

        SyncSelection();
    }

    public void ClearSelection()
    {
        foreach (var item in _all)
        {
            item.IsSelected = false;
        }

        SyncSelection();
    }

    // The three update profiles are modes, not independent tweaks.
    private static bool IsUpdateProfile(TweakDefinition definition) =>
        definition.Id.StartsWith("updates.", StringComparison.OrdinalIgnoreCase);

    private void NormalizeUpdateProfiles(TweakItem selected)
    {
        if (_normalizingProfiles || !selected.IsSelected || !IsUpdateProfile(selected.Definition))
        {
            return;
        }

        _normalizingProfiles = true;
        try
        {
            foreach (var item in _all)
            {
                if (!ReferenceEquals(item, selected) && IsUpdateProfile(item.Definition))
                {
                    item.IsSelected = false;
                }
            }
        }
        finally
        {
            _normalizingProfiles = false;
        }
    }

    private void ApplyFilter()
    {
        var query = _searchText.Trim();
        IEnumerable<TweakItem> items = _all;

        if (_category.Tag != "All")
        {
            items = items.Where(i => i.Definition.Category.ToString() == _category.Tag);
        }

        if (_showDriftOnly)
        {
            items = items.Where(i => _driftIds.Contains(i.Id));
        }

        items = _listFilter switch
        {
            "pending" => items.Where(i => !i.IsApplied),
            "essentials" => items.Where(i => i.Definition.Recommended),
            "preferences" => items.Where(i => i.Definition.Preference),
            "advanced" => items.Where(i => i.Definition.Category == TweakCategory.Advanced || i.Definition.Risk == TweakRisk.Risky),
            _ => items,
        };

        if (query.Length > 0)
        {
            items = items.Where(i =>
                i.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                i.Description.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                i.Id.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        _filtered.Clear();
        _filtered.AddRange(items);
        RebuildView();
    }

    /// <summary>Splits the filtered list into "changes to apply" and "already applied".</summary>
    private void RebuildView()
    {
        PendingTweaks.Clear();
        PreferenceTweaks.Clear();
        ExperimentalTweaks.Clear();
        AppliedTweaks.Clear();

        foreach (var item in _filtered.Where(i => !i.IsApplied && !i.Definition.Preference && !i.Definition.Experimental)
                     .OrderByDescending(i => i.Definition.Recommended)
                     .ThenBy(i => i.Name, StringComparer.CurrentCulture))
        {
            PendingTweaks.Add(item);
        }

        foreach (var item in _filtered.Where(i => !i.IsApplied && i.Definition.Preference)
                     .OrderBy(i => i.Name, StringComparer.CurrentCulture))
        {
            PreferenceTweaks.Add(item);
        }

        foreach (var item in _filtered.Where(i => !i.IsApplied && i.Definition.Experimental)
                     .OrderBy(i => i.Name, StringComparer.CurrentCulture))
        {
            ExperimentalTweaks.Add(item);
        }

        foreach (var item in _filtered.Where(i => i.IsApplied).OrderBy(i => i.Name, StringComparer.CurrentCulture))
        {
            AppliedTweaks.Add(item);
        }

        Raise(nameof(VisibleCountText));
        Raise(nameof(PendingVisibility));
        Raise(nameof(AppliedVisibility));
        Raise(nameof(EmptyVisibility));
        Raise(nameof(PendingCountText));
        Raise(nameof(AppliedCountText));
        Raise(nameof(PendingGroupTitle));
        Raise(nameof(AppliedGroupTitle));
        Raise(nameof(EmptyTitle));
        Raise(nameof(EmptyBody));
        Raise(nameof(PreferenceVisibility));
        Raise(nameof(ExperimentalVisibility));
        Raise(nameof(PreferenceCountText));
        Raise(nameof(ExperimentalCountText));
        Raise(nameof(PreferenceGroupTitle));
        Raise(nameof(ExperimentalGroupTitle));
    }

    private void SyncSelection()
    {
        _selected.Clear();
        _selected.AddRange(_all.Where(i => i.IsSelected));
        Raise(nameof(SelectionSummary));
        Raise(nameof(SelectedCount));
        Raise(nameof(ApplyButtonText));
        Raise(nameof(PlanButtonText));
        Raise(nameof(CanApply));
    }

    public async Task RefreshStatesAsync(CancellationToken ct = default)
    {
        if (_engine is null || IsBusy)
        {
            return;
        }

        IsBusy = true;
        StatusText = L["status.scanning"];
        try
        {
            var progress = new Progress<EngineProgress>(p =>
            {
                StatusText = L.Format("status.scanProgress", p.Done, p.Total);
                SetProgress(p.Done, p.Total);
            });
            var states = await _engine.DetectAllAsync(_all.Select(i => i.Definition).ToList(), progress, ct);
            ApplyStates(states);

            var applied = _all.Count(i => i.IsApplied);
            StatusText = L.Format("status.ready", applied, _all.Count);
        }
        catch (OperationCanceledException)
        {
            StatusText = L["status.cancelled"];
        }
        catch (Exception ex)
        {
            StatusText = L.Format("status.scanFailed", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyStates(IReadOnlyDictionary<string, TweakState> states)
    {
        var changed = _engine?.JournaledTweakIds() ?? [];
        foreach (var item in _all)
        {
            if (states.TryGetValue(item.Id, out var state))
            {
                item.WeApplied = changed.Contains(item.Id);
                item.State = state;
            }
        }

        RebuildView();
        SyncSelection();
        RefreshDrift();
    }

    public async Task<PlanPreview> BuildPlanAsync(CancellationToken ct = default)
    {
        if (_engine is null)
        {
            return new PlanPreview("", 0, 0, false, []);
        }

        var tweaks = _selected.Select(i => i.Definition).ToList();
        var plan = await _engine.PlanAsync(tweaks, ct);

        var builder = new System.Text.StringBuilder();
        foreach (var group in plan.GroupBy(p => (p.TweakId, p.TweakName)))
        {
            var item = _all.FirstOrDefault(i => i.Id == group.Key.TweakId);
            var marker = item?.Definition.Risk switch
            {
                TweakRisk.Caution => "! ",
                TweakRisk.Risky => "!! ",
                _ => "• ",
            };
            builder.AppendLine($"{marker}{item?.Name ?? group.Key.TweakName}");
            foreach (var line in group)
            {
                builder.AppendLine($"     {line.Change}");
            }
        }

        var notes = tweaks
            .Where(t => !string.IsNullOrWhiteSpace(t.Note ?? t.Description) && t.Risk != TweakRisk.Safe)
            .Select(t => L.TweakNote(t))
            .Where(n => n.Length > 0)
            .Distinct()
            .ToList();

        return new PlanPreview(
            builder.ToString().TrimEnd(),
            plan.Select(p => p.TweakId).Distinct().Count(),
            plan.Count,
            tweaks.Any(t => t.Risk == TweakRisk.Risky),
            notes);
    }

    public async Task<ApplyOutcome?> ApplySelectedAsync(CancellationToken ct = default)
    {
        if (_engine is null || !CanApply)
        {
            return null;
        }

        var tweaks = _selected.Select(i => i.Definition).ToList();
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        IsBusy = true;
        StatusText = L["apply.running"];
        try
        {
            var progress = new Progress<EngineProgress>(p =>
            {
                StatusText = L.Format("apply.progress", p.Message, p.Done, p.Total);
                SetProgress(p.Done, p.Total);
            });
            var result = await _engine.ApplyAsync(
                tweaks,
                new ApplyOptions
                {
                    CreateRestorePoint = AppSettings.Current.CreateRestorePoint,
                    ExportRegistry = AppSettings.Current.ExportRegistry,
                },
                progress,
                ct);

            StatusText = result.FailedActions == 0
                ? L.Format("apply.done", result.AppliedActions)
                : L.Format("apply.partial", result.AppliedActions, result.FailedActions);
            Raise(nameof(CanUndo));
            Raise(nameof(LastRunText));

            ApplyStates(await _engine.DetectAllAsync(_all.Select(i => i.Definition).ToList(), null, ct));
            stopwatch.Stop();

            var packages = tweaks.Sum(t => t.Actions.Count(a => a.Type.Equals("appx", StringComparison.OrdinalIgnoreCase)));
            return new ApplyOutcome(result, tweaks.Count, packages, stopwatch.Elapsed);
        }
        catch (OperationCanceledException)
        {
            StatusText = L["status.cancelled"];
            return null;
        }
        catch (Exception ex)
        {
            StatusText = L.Format("apply.error", ex.Message);
            return null;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task<string> RevertLatestAsync(CancellationToken ct = default)
    {
        if (_engine is null)
        {
            return "";
        }

        var journal = JournalStore.CreateDefault().LatestJournal();
        if (journal is null)
        {
            return L["revert.none"];
        }

        IsBusy = true;
        StatusText = L["revert.running"];
        try
        {
            var progress = new Progress<EngineProgress>(p =>
            {
                StatusText = L.Format("apply.progress", p.Message, p.Done, p.Total);
                SetProgress(p.Done, p.Total);
            });
            var result = await _engine.RevertAsync(journal, progress, ct);
            ApplyStates(await _engine.DetectAllAsync(_all.Select(i => i.Definition).ToList(), null, ct));

            var summary = L.Format("revert.result", result.RevertedActions, result.FailedActions);
            return result.Warnings.Count == 0
                ? summary
                : summary + Environment.NewLine + string.Join(Environment.NewLine, result.Warnings.Select(w => "• " + w));
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task RestartExplorerAsync(CancellationToken ct = default)
    {
        if (_engine is null)
        {
            return;
        }

        StatusText = L["restart.explorer"];
        await _engine.RestartExplorerAsync(ct);
    }

    public Task<IReadOnlyList<RestorePointInfo>> ListRestorePointsAsync(CancellationToken ct = default) =>
        _engine is null ? Task.FromResult<IReadOnlyList<RestorePointInfo>>([]) : _engine.ListRestorePointsAsync(ct);

    public Task<(bool Created, string Status)> CreateRestorePointAsync(CancellationToken ct = default) =>
        _engine is null ? Task.FromResult((false, "Unavailable")) : _engine.CreateRestorePointAsync(ct);

    public IReadOnlyList<RegistryBackupInfo> ListRegistryBackups() =>
        _engine?.ListRegistryBackups() ?? [];

    public Task<(bool Ok, string Message)> RestoreRegistryBackupAsync(string path, CancellationToken ct = default) =>
        _engine is null ? Task.FromResult((false, "Unavailable")) : _engine.RestoreRegistryBackupAsync(path, ct);

    public string BackupsDirectory => _engine?.BackupsDirectory ?? "";

    private static int CategoryIndex(TweakCategory category) => category switch
    {
        TweakCategory.Privacy => 0,
        TweakCategory.System => 1,
        TweakCategory.Updates => 2,
        TweakCategory.Apps => 3,
        TweakCategory.Forced => 4,
        TweakCategory.Explorer => 5,
        TweakCategory.Search => 6,
        TweakCategory.Gaming => 7,
        TweakCategory.Advanced => 8,
        _ => 9,
    };
}
