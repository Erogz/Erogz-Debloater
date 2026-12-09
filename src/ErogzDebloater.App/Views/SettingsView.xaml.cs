using System.Diagnostics;
using ErogzDebloater.App.Services;
using ErogzDebloater.App.ViewModels;
using ErogzDebloater.Core;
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
        Loaded += async (_, _) => await RefreshBackupsAsync();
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
        RestoreHeader.Text = L["settings.restorePoints"];
        RestoreHint.Text = L["settings.restoreHint"];
        CreateRestoreButton.Content = L["settings.createRestore"];
        OpenSystemRestoreButton.Content = L["settings.openSystemRestore"];
        RegBackupHeader.Text = L["settings.registryBackups"];
        RegBackupHint.Text = L["settings.registryHint"];
        RestoreBackupButton.Content = L["settings.restoreBackup"];
        OpenBackupFolderButton.Content = L["settings.openBackups"];
        HistoryHeader.Text = L["settings.history"];
        HistoryHint.Text = L["settings.historyHint"];
        UndoRunButton.Content = L["settings.undoSelected"];
        VersionLabel.Text = $"{L["settings.version"]}: {Version}";
        TweakCountLabel.Text = $"{L["settings.tweaks"]}: {_tweakCount}";
        LastRunReportLabel.Text = _vm.LastRunReport;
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
        LastRunReportLabel.Text = _vm.LastRunReport;
        _ = RefreshBackupsAsync();
    }

    public async Task RefreshBackupsAsync(bool showEmpty = true)
    {
        try
        {
            var points = await _vm.ListRestorePointsAsync();
            RestoreList.ItemsSource = points;
            if (points.Count == 0 && showEmpty)
            {
                ShowStatus(RestoreStatus, Localizer.Instance["settings.noRestorePoints"]);
            }
        }
        catch (Exception)
        {
            if (showEmpty)
            {
                ShowStatus(RestoreStatus, Localizer.Instance["settings.noRestorePoints"]);
            }
        }

        RegBackupList.ItemsSource = _vm.ListRegistryBackups();
        if (RegBackupList.Items.Count == 0 && showEmpty)
        {
            ShowStatus(RegBackupStatus, Localizer.Instance["settings.noBackups"]);
        }
    }

    private static void ShowStatus(TextBlock target, string text)
    {
        target.Text = text;
        target.Visibility = string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible;
    }

    private async void OnCreateRestorePoint(object sender, RoutedEventArgs e)
    {
        var L = Localizer.Instance;
        CreateRestoreButton.IsEnabled = false;
        ShowStatus(RestoreStatus, L["apply.working"]);
        try
        {
            var (created, _) = await _vm.CreateRestorePointAsync();
            ShowStatus(RestoreStatus, created ? L["settings.restoreDone"] : L["settings.restoreFailed"]);
        }
        finally
        {
            CreateRestoreButton.IsEnabled = true;
        }

        await RefreshBackupsAsync(showEmpty: false);
    }

    private void OnOpenSystemRestore(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo("rstrui.exe") { UseShellExecute = true });
        }
        catch (Exception)
        {
            // Opening the tool is a convenience.
        }
    }

    private async void OnRestoreRegistryBackup(object sender, RoutedEventArgs e)
    {
        if (RegBackupList.SelectedItem is not RegistryBackupInfo backup)
        {
            return;
        }

        var L = Localizer.Instance;
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = L["settings.restoreConfirmTitle"],
            Content = new TextBlock { Text = L["settings.restoreConfirmBody"], TextWrapping = TextWrapping.Wrap },
            PrimaryButtonText = L["settings.restoreBackup"],
            CloseButtonText = L["dialog.cancel"],
            DefaultButton = ContentDialogButton.Close,
        };

        if (await dialog.ShowAsync() != ContentDialogResult.Primary)
        {
            return;
        }

        var (ok, _) = await _vm.RestoreRegistryBackupAsync(backup.Path);
        ShowStatus(RegBackupStatus, ok ? L["settings.restoreDone"] : L["settings.restoreFailed"]);
    }

    private void OnOpenBackupFolder(object sender, RoutedEventArgs e)
    {
        try
        {
            var folder = _vm.BackupsDirectory;
            Directory.CreateDirectory(folder);
            Process.Start(new ProcessStartInfo(folder) { UseShellExecute = true });
        }
        catch (Exception)
        {
            // Opening the folder is a convenience.
        }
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
