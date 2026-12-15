using System.ComponentModel;
using System.Diagnostics;
using ErogzDebloater.App.Services;
using ErogzDebloater.App.ViewModels;
using ErogzDebloater.App.Views;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

namespace ErogzDebloater.App;

public sealed partial class MainWindow : Window
{
    private readonly SettingsView _settingsView;
    private bool _switchingNav;
    private string _currentTag = "All";
    private string? _updateVersionLabel;

    public MainWindow()
    {
        InitializeComponent();

        ViewModel = new MainViewModel();
        RootGrid.DataContext = ViewModel;

        Title = Localizer.Instance["app.title"];
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(TitleBarArea);
        RootGrid.ActualThemeChanged += (_, _) => ApplyTitleBarTheme();
        TrySetBackdrop();
        TrySetIcon();

        _settingsView = new SettingsView(ViewModel);
        _settingsView.LanguageChanged += OnLanguageChanged;
        _settingsView.ThemeChanged += OnThemeChanged;

        ApplyTheme(AppSettings.Current.Theme);
        ApplyLocalization();
        VersionText.Text = $"v{typeof(MainWindow).Assembly.GetName().Version?.ToString(3)}";

        var find = new KeyboardAccelerator { Key = Windows.System.VirtualKey.F, Modifiers = Windows.System.VirtualKeyModifiers.Control };
        find.Invoked += (_, args) =>
        {
            SearchBox.Focus(FocusState.Programmatic);
            args.Handled = true;
        };
        SearchBox.KeyboardAccelerators.Add(find);

        var command = new KeyboardAccelerator { Key = Windows.System.VirtualKey.K, Modifiers = Windows.System.VirtualKeyModifiers.Control };
        command.Invoked += (_, args) =>
        {
            SearchBox.Focus(FocusState.Programmatic);
            args.Handled = true;
        };
        SearchBox.KeyboardAccelerators.Add(command);

        RootGrid.Loaded += OnRootLoaded;

        try
        {
            AppWindow.Resize(new Windows.Graphics.SizeInt32(1240, 860));
        }
        catch (Exception)
        {
            // Resizing is cosmetic.
        }
    }

    public MainViewModel ViewModel { get; }

    private static Localizer L => Localizer.Instance;

    private void TrySetBackdrop()
    {
        try
        {
            SystemBackdrop = new MicaBackdrop();
        }
        catch (Exception)
        {
            try
            {
                SystemBackdrop = new DesktopAcrylicBackdrop();
            }
            catch (Exception)
            {
                // Window still works without a system backdrop.
            }
        }
    }

    private void TrySetIcon()
    {
        try
        {
            var folder = Path.Combine(AppContext.BaseDirectory, "Assets");
            var logoPath = Path.Combine(folder, "logo.png");
            if (File.Exists(logoPath))
            {
                LogoImage.Source = new BitmapImage(new Uri(logoPath));
            }

            var icon = Path.Combine(folder, "app.ico");
            if (File.Exists(icon))
            {
                AppWindow.SetIcon(icon);
            }
        }
        catch (Exception)
        {
            // A missing icon must never block startup.
        }
    }

    private void BuildNavigation(string? selectedTag = null)
    {
        var tag = selectedTag ?? _currentTag;

        _switchingNav = true;
        try
        {
            Nav.MenuItems.Clear();
            Nav.MenuItems.Add(NavItem(L["nav.all"], "All", "\uE71D"));
            foreach (var category in MainViewModel.CategoryList)
            {
                Nav.MenuItems.Add(NavItem(category.Title, category.Tag, category.Glyph));
            }

            var items = Nav.MenuItems.OfType<NavigationViewItem>().ToList();
            Nav.SelectedItem = tag == "settings"
                ? null
                : items.FirstOrDefault(i => (string?)i.Tag == tag) ?? Nav.MenuItems[0];
        }
        finally
        {
            _switchingNav = false;
        }

        if (tag == "settings")
        {
            ShowSettings();
            return;
        }

        ShowTweaks(tag);
    }

    private void ShowSettings()
    {
        _currentTag = "settings";
        _switchingNav = true;
        Nav.SelectedItem = null;
        _switchingNav = false;
        _settingsView.RefreshHistory();
        Nav.Content = _settingsView;
        // Keep the command bar mounted so nothing jumps; only its actions hide.
        ActionPanel.Visibility = Visibility.Collapsed;
        DispatcherQueue.TryEnqueue(() =>
        {
            _switchingNav = true;
            Nav.SelectedItem = null;
            _switchingNav = false;
        });
    }

    private void ShowTweaks(string tag)
    {
        _currentTag = tag;
        Nav.Content = TweaksPage;
        ActionPanel.Visibility = Visibility.Visible;
        ViewModel.SetCategory(tag);
        SyncDriftBar();
    }

    private void SyncDriftBar()
    {
        DriftBar.Title = ViewModel.DriftTitle;
        DriftBar.Message = ViewModel.DriftMessage;
        DriftBarActionText.Text = ViewModel.DriftActionText;
        DriftBar.IsOpen = ViewModel.DriftBarVisibility == Visibility.Visible;
    }

    private async void OnRescanClick(object sender, RoutedEventArgs e)
    {
        await ViewModel.RefreshStatesAsync();
        JournalHint.Text = ViewModel.LatestJournalText;
        SyncDriftBar();
    }

    private void OnFilterChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ViewModel is null ||
            sender is not ComboBox { SelectedItem: ComboBoxItem { Tag: string tag } })
        {
            return;
        }

        ViewModel.SetFilter(tag);
    }

    private void OnDriftBarAction(object sender, RoutedEventArgs e)
    {
        if (ViewModel.IsDriftFiltered)
        {
            ViewModel.ClearDriftFilter();
        }
        else
        {
            BuildNavigation("All");
            FilterCombo.SelectedIndex = 0;
            ViewModel.ShowDrift();
        }

        SyncDriftBar();
    }

    private void OnDriftBarClosed(InfoBar sender, object args)
    {
        ViewModel.DismissDrift();
        SyncDriftBar();
    }

    private void OnOpenSettings(object sender, RoutedEventArgs e) => ShowSettings();

    private static NavigationViewItem NavItem(string text, string tag, string glyph) => new()
    {
        Content = text,
        Tag = tag,
        Icon = new FontIcon { Glyph = glyph },
    };

    private void ApplyLocalization()
    {
        Title = L["app.title"];
        AppTitleText.Text = L["app.title"];
        TaglineText.Text = L["app.tagline"];
        SearchBox.PlaceholderText = L["search.placeholder"];
        ToolTipService.SetToolTip(SearchBox, "Ctrl+K");
        ToolTipService.SetToolTip(RescanButton, L["toolbar.rescan"]);
        AutomationProperties.SetName(RescanButton, L["toolbar.rescan"]);
        ToolTipService.SetToolTip(SettingsButton, L["nav.settings"]);
        AutomationProperties.SetName(SettingsButton, L["nav.settings"]);
        AutomationProperties.SetName(ThemeButton, L["theme.toggle"]);
        SelectRecommendedText.Text = L["toolbar.recommended"];
        SelectAllText.Text = L["toolbar.all"];
        ClearText.Text = L["toolbar.clear"];
        FilterAll.Content = L["filter.all"];
        FilterPending.Content = L["filter.pending"];
        FilterRecommended.Content = L["filter.essentials"];
        FilterPreferences.Content = L["filter.preferences"];
        FilterAdvanced.Content = L["filter.advanced"];
        RevertText.Text = L["action.revert"];
        AdminBar.Title = L["admin.title"];
        AdminBar.Message = L["admin.message"];
        ElevateText.Text = L["admin.restart"];
        BadgeLegend.Text = L["legend.badges"];
        ToolTipService.SetToolTip(RevertButton,
            ViewModel.CanUndo ? L["action.revert"] : L["undo.empty"]);
        JournalHint.Text = ViewModel.LatestJournalText;

        SyncDriftBar();

        if (UpdateBar.IsOpen && _updateVersionLabel is not null)
        {
            UpdateBar.Title = L.Format("update.title", _updateVersionLabel);
            UpdateBar.Message = L["update.message"];
            UpdateBarActionText.Text = L["update.action"];
        }

        var updateSiteUrl = UpdateChecker.SiteUrlFor(Localizer.Instance.Language);
        if (UpdateButton.Tag is not null)
        {
            UpdateButton.Tag = updateSiteUrl;
            ToolTipService.SetToolTip(UpdateButton, updateSiteUrl);
        }

        if (UpdateBar.IsOpen)
        {
            UpdateBar.Tag = updateSiteUrl;
        }

        UpdateThemeUi();
        _settingsView.ApplyLocalization();
        ViewModel.RefreshLocalization();
        BuildNavigation();
    }

    private void ApplyTheme(string theme)
    {
        RootGrid.RequestedTheme = theme switch
        {
            "light" => ElementTheme.Light,
            "dark" => ElementTheme.Dark,
            _ => ElementTheme.Default,
        };

        ApplyTitleBarTheme();
        UpdateThemeUi();
    }

    /// <summary>
    /// The caption buttons are drawn by Windows, so they do not follow the XAML
    /// theme. Match them to the window content or they turn white on white.
    /// </summary>
    private void ApplyTitleBarTheme()
    {
        var dark = RootGrid.ActualTheme == ElementTheme.Dark;
        var bar = AppWindow.TitleBar;
        var transparent = Windows.UI.Color.FromArgb(0, 0, 0, 0);

        bar.ButtonBackgroundColor = transparent;
        bar.ButtonInactiveBackgroundColor = transparent;
        bar.ButtonForegroundColor = dark
            ? Windows.UI.Color.FromArgb(255, 255, 255, 255)
            : Windows.UI.Color.FromArgb(255, 26, 26, 26);
        bar.ButtonInactiveForegroundColor = dark
            ? Windows.UI.Color.FromArgb(255, 160, 160, 160)
            : Windows.UI.Color.FromArgb(255, 122, 122, 122);
        bar.ButtonHoverBackgroundColor = dark
            ? Windows.UI.Color.FromArgb(255, 45, 45, 45)
            : Windows.UI.Color.FromArgb(255, 229, 229, 229);
        bar.ButtonHoverForegroundColor = bar.ButtonForegroundColor;
        bar.ButtonPressedBackgroundColor = dark
            ? Windows.UI.Color.FromArgb(255, 58, 58, 58)
            : Windows.UI.Color.FromArgb(255, 218, 218, 218);
        bar.ButtonPressedForegroundColor = bar.ButtonForegroundColor;
    }

    /// <summary>Icon-only theme button: shows the theme you would switch to.</summary>
    private void UpdateThemeUi()
    {
        var isDark = RootGrid.ActualTheme == ElementTheme.Dark;
        ThemeIcon.Glyph = isDark ? "\uE706" : "\uE708";
        ToolTipService.SetToolTip(ThemeButton, isDark ? L["theme.toLight"] : L["theme.toDark"]);
    }

    private void OnLanguageChanged(object? sender, string code)
    {
        _ = code;
        ApplyLocalization();
    }

    private void OnThemeChanged(object? sender, string theme) => ApplyTheme(theme);

    private async void OnRootLoaded(object sender, RoutedEventArgs e)
    {
        SearchBox.Focus(FocusState.Programmatic);

        if (ViewModel.StartupError is not null)
        {
            await ShowDialogAsync(L["dialog.catalogErrorTitle"], ViewModel.StartupError);
            return;
        }

        await ViewModel.RefreshStatesAsync();
        SyncDriftBar();

        try
        {
            var update = await UpdateChecker.CheckAsync();
            if (update is not null)
            {
                var siteUrl = UpdateChecker.SiteUrlFor(Localizer.Instance.Language);
                UpdateText.Text = $"v{update.Version}";
                ToolTipService.SetToolTip(UpdateButton, siteUrl);
                UpdateButton.Tag = siteUrl;
                UpdateButton.Visibility = Visibility.Visible;

                if (!string.Equals(AppSettings.Current.NotifiedUpdateVersion, update.Version, StringComparison.OrdinalIgnoreCase))
                {
                    AppSettings.Current.NotifiedUpdateVersion = update.Version;
                    AppSettings.Current.Save();

                    _updateVersionLabel = update.Version;
                    UpdateBar.Title = L.Format("update.title", _updateVersionLabel);
                    UpdateBar.Message = L["update.message"];
                    UpdateBarActionText.Text = L["update.action"];
                    UpdateBar.Tag = siteUrl;
                    UpdateBar.IsOpen = true;
                }
            }
        }
        catch (Exception)
        {
            // Update checks never block or bother the user.
        }
    }

    private void OnUpdateClick(object sender, RoutedEventArgs e)
    {
        if (UpdateButton.Tag is string url)
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
    }

    private void OnUpdateBarAction(object sender, RoutedEventArgs e)
    {
        if (UpdateBar.Tag is string url)
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }

        UpdateBar.IsOpen = false;
    }

    private void OnUpdateBarClosed(InfoBar sender, object args) => UpdateBar.IsOpen = false;

    private void OnNavSelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (_switchingNav || args.SelectedItem is not NavigationViewItem { Tag: string tag })
        {
            return;
        }

        if (tag == "settings")
        {
            ShowSettings();
            return;
        }

        ShowTweaks(tag);
    }

    private void OnSelectRecommended(object sender, RoutedEventArgs e) => ViewModel.SelectRecommended();

    private void OnSelectAll(object sender, RoutedEventArgs e) => ViewModel.SelectAllVisible();

    private void OnClearSelection(object sender, RoutedEventArgs e) => ViewModel.ClearSelection();

    private void OnTogglePending(object sender, RoutedEventArgs e) => ViewModel.TogglePending();

    private void OnToggleApplied(object sender, RoutedEventArgs e) => ViewModel.ToggleApplied();

    private void OnTogglePreference(object sender, RoutedEventArgs e) => ViewModel.TogglePreference();

    private void OnToggleExperimental(object sender, RoutedEventArgs e) => ViewModel.ToggleExperimental();

    private void OnToggleTheme(object sender, RoutedEventArgs e)
    {
        var goDark = RootGrid.ActualTheme != ElementTheme.Dark;
        AppSettings.Current.Theme = goDark ? "dark" : "light";
        AppSettings.Current.Save();
        ApplyTheme(goDark ? "dark" : "light");
    }

    /// <summary>Clicking a card opens its research panel.</summary>
    private async void OnCardClick(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: TweakItem item } card)
        {
            return;
        }

        item.IsExpanded = !item.IsExpanded;

        if (item.IsExpanded)
        {
            await ViewModel.RefreshPreviewAsync(item);
        }

        if (item.IsExpanded && AnimationsEnabled)
        {
            try
            {
                card.StartBringIntoView(new BringIntoViewOptions
                {
                    AnimationDesired = true,
                    VerticalAlignmentRatio = 0.15,
                });
            }
            catch (Exception)
            {
                // Scrolling into view is a convenience; never let it break the toggle.
            }
        }
    }

    private static bool AnimationsEnabled
    {
        get
        {
            try
            {
                return new Windows.UI.ViewManagement.UISettings().AnimationsEnabled;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }

    private static bool IsInsideCheckBox(DependencyObject? node)
    {
        while (node is not null)
        {
            if (node is CheckBox)
            {
                return true;
            }

            node = VisualTreeHelper.GetParent(node);
        }

        return false;
    }

    /// <summary>Space toggles the selection without leaving the card.</summary>
    private void OnCardKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Space &&
            sender is FrameworkElement { DataContext: TweakItem item } &&
            item.CanSelect)
        {
            item.IsSelected = !item.IsSelected;
            e.Handled = true;
        }
    }

    private async void OnRevertTweakClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: TweakItem item })
        {
            await ViewModel.RevertTweakAsync(item);
            _settingsView.RefreshHistory();
        }
    }

    private void OnElevateClick(object sender, RoutedEventArgs e)
    {
        var processPath = Environment.ProcessPath;
        if (string.IsNullOrEmpty(processPath))
        {
            return;
        }

        // Release the single-instance mutex first so the elevated copy can acquire it
        // while this window is still tearing down.
        App.ReleaseSingleInstance();
        try
        {
            Process.Start(new ProcessStartInfo(processPath) { UseShellExecute = true, Verb = "runas" });
            Application.Current.Exit();
        }
        catch (Win32Exception)
        {
            // User declined the elevation request.
            App.AcquireSingleInstance();
        }
        catch (Exception ex)
        {
            App.AcquireSingleInstance();
            _ = ShowDialogAsync(L["admin.title"], ex.Message);
        }
    }

    private async void OnPlanClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedCount == 0)
        {
            await ShowDialogAsync(L["dialog.emptyTitle"], L["dialog.emptyBody"]);
            return;
        }

        var preview = await ViewModel.BuildPlanAsync();
        var dialog = new ContentDialog
        {
            XamlRoot = RootGrid.XamlRoot,
            Title = L.Format("dialog.planTitle", preview.TweakCount, preview.LineCount),
            Content = PlanContent(preview.Text, preview.Notes),
            PrimaryButtonText = L["dialog.close"],
            DefaultButton = ContentDialogButton.Primary,
        };

        await dialog.ShowAsync();
    }

    private StackPanel BuildConfirmContent()
    {
        var panel = new StackPanel { Spacing = 10 };
        panel.Children.Add(new TextBlock { TextWrapping = TextWrapping.Wrap, Text = L["dialog.confirmBody"] });

        if (AppSettings.Current.CreateRestorePoint)
        {
            panel.Children.Add(new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                Opacity = 0.8,
                Text = L["dialog.restoreNote"],
            });
        }

        return panel;
    }

    private async void OnApplyClick(object sender, RoutedEventArgs e)
    {
        if (!ViewModel.CanApply)
        {
            return;
        }

        var preview = await ViewModel.BuildPlanAsync();
        var confirm = new ContentDialog
        {
            XamlRoot = RootGrid.XamlRoot,
            Title = L.Format("dialog.confirmTitle", preview.TweakCount),
            Content = BuildConfirmContent(),
            PrimaryButtonText = L["dialog.apply"],
            CloseButtonText = L["dialog.cancel"],
            DefaultButton = ContentDialogButton.Close,
        };

        if (await confirm.ShowAsync() != ContentDialogResult.Primary)
        {
            return;
        }

        var outcome = await ViewModel.ApplySelectedAsync();
        JournalHint.Text = ViewModel.LatestJournalText;
        SyncDriftBar();

        if (outcome is null)
        {
            await ShowDialogAsync(L["dialog.doneTitle"], ViewModel.StatusText);
            return;
        }

        var result = outcome.Result;
        var summary = L.Format("dialog.summary", result.AppliedActions, result.FailedActions) +
                      Environment.NewLine +
                      L.Format("impact.summary", outcome.TweakCount, outcome.PackageActions,
                          outcome.Duration.TotalSeconds.ToString("0.#")) +
                      Environment.NewLine + Environment.NewLine +
                      L["dialog.journal"] + Environment.NewLine + result.JournalPath;

        if (result.FailedActions > 0)
        {
            summary += Environment.NewLine + Environment.NewLine + L["dialog.nextStep"];
        }

        if (result.Warnings.Count > 0)
        {
            summary += Environment.NewLine + Environment.NewLine + L["dialog.warnings"] + Environment.NewLine +
                       string.Join(Environment.NewLine, result.Warnings.Select(w => "• " + w));
        }

        var done = new ContentDialog
        {
            XamlRoot = RootGrid.XamlRoot,
            Title = result.FailedActions == 0 ? L["dialog.doneTitle"] : L["dialog.partialTitle"],
            Content = new ScrollViewer
            {
                MaxHeight = 420,
                Content = new TextBlock { Text = summary, TextWrapping = TextWrapping.Wrap, FontSize = 13 },
            },
            PrimaryButtonText = result.NeedsExplorerRestart ? L["dialog.restartExplorer"] : L["dialog.close"],
            CloseButtonText = result.NeedsExplorerRestart ? L["dialog.later"] : null,
            DefaultButton = ContentDialogButton.Primary,
        };

        var choice = await done.ShowAsync();
        if (choice == ContentDialogResult.Primary && result.NeedsExplorerRestart)
        {
            await ViewModel.RestartExplorerAsync();
        }
    }

    private async void OnRevertClick(object sender, RoutedEventArgs e)
    {
        var confirm = new ContentDialog
        {
            XamlRoot = RootGrid.XamlRoot,
            Title = L["dialog.revertTitle"],
            Content = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                Text = L["dialog.revertBody"],
            },
            PrimaryButtonText = L["dialog.revertAction"],
            CloseButtonText = L["dialog.cancel"],
            DefaultButton = ContentDialogButton.Close,
        };

        if (await confirm.ShowAsync() != ContentDialogResult.Primary)
        {
            return;
        }

        var summary = await ViewModel.RevertLatestAsync();
        SyncDriftBar();
        await ShowDialogAsync(L["dialog.revertTitle"], summary);
    }

    private static ScrollViewer PlanContent(string text, IReadOnlyList<string> notes)
    {
        var panel = new StackPanel { Spacing = 10 };
        panel.Children.Add(new TextBlock
        {
            Text = text,
            TextWrapping = TextWrapping.Wrap,
            FontFamily = new FontFamily("Cascadia Mono, Consolas"),
            FontSize = 12,
        });

        foreach (var note in notes)
        {
            panel.Children.Add(new TextBlock
            {
                Text = "! " + note,
                TextWrapping = TextWrapping.Wrap,
                FontSize = 12,
                Foreground = new SolidColorBrush(Windows.UI.Color.FromArgb(0xFF, 0xE8, 0x6A, 0x33)),
            });
        }

        return new ScrollViewer { MaxHeight = 420, MinWidth = 560, Content = panel };
    }

    private async Task ShowDialogAsync(string title, string message)
    {
        var dialog = new ContentDialog
        {
            XamlRoot = RootGrid.XamlRoot,
            Title = title,
            Content = new ScrollViewer
            {
                MaxHeight = 420,
                Content = new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap, FontSize = 13 },
            },
            PrimaryButtonText = L["dialog.ok"],
            DefaultButton = ContentDialogButton.Primary,
        };

        await dialog.ShowAsync();
    }
}
