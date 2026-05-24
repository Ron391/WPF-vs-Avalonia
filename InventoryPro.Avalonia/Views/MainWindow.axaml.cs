using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace InventoryPro.Avalonia.Views;

/// <summary>
/// Avalonia uses Window from the Avalonia.Controls namespace,
/// not System.Windows — a key namespace difference to call out on camera.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}
