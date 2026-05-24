using Avalonia;
using Avalonia.ReactiveUI;

namespace InventoryPro.Avalonia;

/// <summary>
/// Entry point. Avalonia uses a builder pattern — note how this differs
/// from WPF's App.xaml / StartupUri approach.
/// </summary>
internal class Program
{
    // Avalonia requires this method to be static and named Main
    [STAThread]
    public static void Main(string[] args) =>
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
                  .UsePlatformDetect()      // auto-selects Win32/X11/macOS backend
                  .UseReactiveUI()          // ReactiveUI integration
                  .LogToTrace();
}
