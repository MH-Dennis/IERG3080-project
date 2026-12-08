using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace Accretion.Wpf;

/// <summary>
/// Application entry point. Adds a last-resort error handler so an unexpected exception
/// shows a friendly message and is logged instead of silently crashing the game.
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        base.OnStartup(e);
    }

    private static void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        string logPath = Path.Combine(Path.GetTempPath(), "Accretion-error.log");
        try
        {
            File.AppendAllText(logPath, $"[{DateTime.Now:u}] {e.Exception}{Environment.NewLine}");
        }
        catch (IOException)
        {
            // Logging is best effort only.
        }

        MessageBox.Show(
            $"Something went wrong and the game has to close:\n{e.Exception.Message}\n\nDetails were written to:\n{logPath}",
            "Accretion",
            MessageBoxButton.OK,
            MessageBoxImage.Error);

        // Mark as handled so Windows does not show its crash dialog, then close cleanly
        // (continuing could repeat the same error every frame).
        e.Handled = true;
        Current.Shutdown(1);
    }
}
