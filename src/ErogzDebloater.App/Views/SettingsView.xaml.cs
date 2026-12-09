using System.Diagnostics;
using ErogzDebloater.App.Services;
using ErogzDebloater.App.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ErogzDebloater.App.Views;

public sealed partial class SettingsView : UserControl
{
    private readonly int _tweakCount;
    private readonly MainViewModel _vm;
    private bool _loading;

    public SettingsView(MainViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        _tweakCount = vm.TweakCount;
        HistoryList.ItemsSource = vm.Runs;

        _loading = true;
        foreach (var (code, label) in Localizer.Languages)
        {
            LanguageCombo.Items.Add(new ComboBoxItem { Content = label, Tag = code });
        }

        foreach (var code in new[] { "system", "light", "dark" })
        {
            ThemeCombo.Items.Add(new ComboBoxItem { Tag = code });
        }

        LanguageCombo.SelectedIndex = Math.Max(0,
            Array.FindIndex(Localizer.Languages, l => l.Code == Localizer.Instance.Language));
        ThemeCombo.SelectedIndex = AppSettings.Current.Theme switch
        {
            "light" => 1,
            "dark" => 2,
            _ => 0,
        };

        RestorePointToggle.IsOn = AppSettings.Current.CreateRestorePoint;
        ExportRegistryToggle.IsOn = AppSettings.Current.ExportRegistry;
        _loading = false;

        ApplyLocalization();
    }

    public event EventHandler<string>? LanguageChanged;

    public event EventHandler<string>? ThemeChanged;

    public void ApplyLocalization()
    {
        var L = Localizer.Instance;
        TitleText.Text = L["settings.title"];
        SubtitleText.Text = L["settings.subtitle"];
        LanguageHeader.Text = L["settings.language"];
        AppearanceHeader.Text = L["settings.appearance"];
        SafetyHeader.Text = L["settings.safety"];
        DataHeader.Text = L["settings.data"];
        AboutHeader.Text = L["settings.about"];
        AboutText.Text = L["settings.aboutText"];
        RestorePointToggle.Header = L["settings.restorePoint"];
        RestorePointToggle.OnContent = L["toggle.on"];
        RestorePointToggle.OffContent = L["toggle.off"];
        RestorePointHint.Text = L["settings.restorePointHint"];
        ExportRegistryToggle.Header = L["settings.exportRegistry"];
        ExportRegistryToggle.OnContent = L["toggle.on"];
        ExportRegistryToggle.OffContent = L["toggle.off"];
        ExportRegistryHint.Text = L["settings.exportRegistryHint"];
        OpenFolderText.Text = L["settings.openFolder"];
        HistoryHeader.Text = L["settings.history"];
        HistoryHint.Text = L["settings.historyHint"];
        UndoRunButton.Content = L["settings.undoSelected"];
        VersionLabel.Text = $"{L["settings.version"]}: {Version}";
        TweakCountLabel.Text = $"{L["settings.tweaks"]}: {_tweakCount}";
        SetThemeLabels();
    }

    private void SetThemeLabels()
    {
        var L = Localizer.Instance;
        var labels = new[] { L["settings.themeSystem"], L["settings.themeLight"], L["settings.themeDark"] };
        var selected = ThemeCombo.SelectedIndex;

        _loading = true;
        try
        {
            for (var i = 0; i < ThemeCombo.Items.Count && i < labels.Length; i++)
            {
                if (ThemeCombo.Items[i] is ComboBoxItem item)
                {
                    item.Content = labels[i];
                }
            }

            // WinUI caches the selection box text; re-select to force a redraw.
            ThemeCombo.SelectedIndex = -1;
            ThemeCombo.SelectedIndex = selected;
        }
        finally
        {
            _loading = false;
        }
    }

    private static string Version =>
        typeof(SettingsView).Assembly.GetName().Version?.ToString(3) ?? "1.0.0";

    private void OnLanguageChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || LanguageCombo.SelectedItem is not ComboBoxItem { Tag: string code })
        {
            return;
        }

        Localizer.Instance.SetLanguage(code);
        ApplyLocalization();
        LanguageChanged?.Invoke(this, code);
    }

    private void OnThemeChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_loading || ThemeCombo.SelectedItem is not ComboBoxItem { Tag: string theme })
        {
            return;
        }

        AppSettings.Current.Theme = theme;
        AppSettings.Current.Save();
        ThemeChanged?.Invoke(this, theme);
    }

    private void OnRestorePointToggled(object sender, RoutedEventArgs e)
    {
        if (_loading)
        {
            return;
        }

        AppSettings.Current.CreateRestorePoint = RestorePointToggle.IsOn;
        AppSettings.Current.Save();
    }

    private void OnExportRegistryToggled(object sender, RoutedEventArgs e)
    {
        if (_loading)
        {
            return;
        }

        AppSettings.Current.ExportRegistry = ExportRegistryToggle.IsOn;
        AppSettings.Current.Save();
    }

    public void RefreshHistory()
    {
        var hadSelection = HistoryList.SelectedIndex;
        _vm.RefreshRuns();
        HistoryList.SelectedIndex = HistoryList.Items.Count == 0
            ? -1
            : Math.Min(Math.Max(hadSelection, 0), HistoryList.Items.Count - 1);
    }

    private async void OnUndoRun(object sender, RoutedEventArgs e)
    {
        if (HistoryList.SelectedItem is RunItem run)
        {
            await _vm.RevertRunAsync(run.Path);
            RefreshHistory();
        }
    }

    private void OnOpenFolder(object sender, RoutedEventArgs e)
    {
        try
        {
            var folder = Path.Combine(AppSettings.Directory, "journals");
            Directory.CreateDirectory(folder);
            Process.Start(new ProcessStartInfo(folder) { UseShellExecute = true });
        }
        catch (Exception)
        {
            // Opening the folder is a convenience, not a requirement.
        }
    }
}
