using System.Threading;
using Microsoft.UI.Xaml;

namespace ErogzDebloater.App;

public partial class App : Application
{
    private static Mutex? _singleInstance;
    private Window? _window;

    public App()
    {
        _singleInstance = new Mutex(initiallyOwned: true, @"Local\ErogzDebloater.SingleInstance", out var createdNew);
        if (!createdNew)
        {
            // A second window would compete for the same journal and settings.
            _singleInstance.Dispose();
            Environment.Exit(0);
        }

        InitializeComponent();
        UnhandledException += OnUnhandledException;
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();
        _window.Activate();
    }

    private static void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        // Keep a trace even when there is no debugger attached.
        try
        {
            var directory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ErogzDebloater");
            Directory.CreateDirectory(directory);
            File.AppendAllText(
                Path.Combine(directory, "crash.log"),
                $"[{DateTimeOffset.Now:O}] {e.Exception}{Environment.NewLine}{Environment.NewLine}");
        }
        catch
        {
            // Logging must never crash the handler.
        }
    }
}
