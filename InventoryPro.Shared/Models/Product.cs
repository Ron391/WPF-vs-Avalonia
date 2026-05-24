using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace InventoryPro.Shared.Models;

/// <summary>
/// Shared product model used by both the WPF and Avalonia projects.
/// Demonstrates how a common domain layer can be shared across UI frameworks.
/// </summary>
public class Product : INotifyPropertyChanged
{
    private int _id;
    private string _name = string.Empty;
    private string _category = string.Empty;
    private int _stock;
    private decimal _price;
    private string _status = string.Empty;

    public int Id
    {
        get => _id;
        set { _id = value; OnPropertyChanged(); }
    }

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public string Category
    {
        get => _category;
        set { _category = value; OnPropertyChanged(); }
    }

    public int Stock
    {
        get => _stock;
        set
        {
            _stock = value;
            OnPropertyChanged();
            // Auto-update status when stock changes
            Status = value switch
            {
                0 => "Out of Stock",
                <= 10 => "Low Stock",
                _ => "In Stock"
            };
        }
    }

    public decimal Price
    {
        get => _price;
        set { _price = value; OnPropertyChanged(); }
    }

    public string Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
