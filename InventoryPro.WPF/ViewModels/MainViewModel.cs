using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using InventoryPro.Shared.Models;

namespace InventoryPro.WPF.ViewModels;

/// <summary>
/// ViewModel for the WPF InventoryPro dashboard.
/// Uses standard WPF INotifyPropertyChanged pattern.
/// Note how this ViewModel is nearly identical to its Avalonia counterpart —
/// the real difference lives in the XAML, not the C#.
/// </summary>
public class MainViewModel : INotifyPropertyChanged
{
    // ── Fields ──────────────────────────────────────────────────────────────
    private string _searchText = string.Empty;
    private Product? _selectedProduct;
    private string _statusMessage = "Ready";
    private int _totalProducts;
    private int _lowStockCount;
    private decimal _totalValue;

    // ── Properties ──────────────────────────────────────────────────────────
    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<Product> FilteredProducts { get; } = new();

    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            OnPropertyChanged();
            ApplyFilter();
        }
    }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set { _selectedProduct = value; OnPropertyChanged(); }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set { _statusMessage = value; OnPropertyChanged(); }
    }

    public int TotalProducts
    {
        get => _totalProducts;
        set { _totalProducts = value; OnPropertyChanged(); }
    }

    public int LowStockCount
    {
        get => _lowStockCount;
        set { _lowStockCount = value; OnPropertyChanged(); }
    }

    public decimal TotalValue
    {
        get => _totalValue;
        set { _totalValue = value; OnPropertyChanged(); }
    }

    // ── Commands ─────────────────────────────────────────────────────────────
    public ICommand AddProductCommand { get; }
    public ICommand DeleteProductCommand { get; }
    public ICommand RefreshCommand { get; }

    // ── Constructor ──────────────────────────────────────────────────────────
    public MainViewModel()
    {
        AddProductCommand = new RelayCommand(AddProduct);
        DeleteProductCommand = new RelayCommand(DeleteProduct, () => SelectedProduct != null);
        RefreshCommand = new RelayCommand(LoadSeedData);

        LoadSeedData();
    }

    // ── Methods ──────────────────────────────────────────────────────────────
    private void LoadSeedData()
    {
        Products.Clear();

        var seed = new List<Product>
        {
            new() { Id=1, Name="Wireless Keyboard",    Category="Peripherals",  Stock=42,  Price=79.99m },
            new() { Id=2, Name="USB-C Hub 7-Port",     Category="Accessories",  Stock=7,   Price=49.99m },
            new() { Id=3, Name="27\" 4K Monitor",      Category="Displays",     Stock=0,   Price=549.00m },
            new() { Id=4, Name="Mechanical Mouse",     Category="Peripherals",  Stock=28,  Price=89.99m },
            new() { Id=5, Name="NVMe SSD 1TB",         Category="Storage",      Stock=15,  Price=119.99m },
            new() { Id=6, Name="Laptop Stand Aluminium",Category="Accessories", Stock=3,   Price=34.99m },
            new() { Id=7, Name="Webcam 4K 60fps",      Category="Peripherals",  Stock=9,   Price=149.99m },
            new() { Id=8, Name="Desk Lamp LED",        Category="Lighting",     Stock=22,  Price=44.99m },
        };

        foreach (var p in seed) Products.Add(p);
        ApplyFilter();
        RecalculateStats();
        StatusMessage = $"Loaded {Products.Count} products  •  WPF Edition";
    }

    private void ApplyFilter()
    {
        FilteredProducts.Clear();
        var filtered = string.IsNullOrWhiteSpace(SearchText)
            ? Products
            : Products.Where(p =>
                p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                p.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

        foreach (var p in filtered) FilteredProducts.Add(p);
        RecalculateStats();
    }

    private void AddProduct()
    {
        var next = Products.Count + 1;
        var p = new Product
        {
            Id = next,
            Name = $"New Product {next}",
            Category = "Uncategorised",
            Stock = 10,
            Price = 9.99m
        };
        Products.Add(p);
        ApplyFilter();
        SelectedProduct = p;
        StatusMessage = $"Added \"{p.Name}\"";
    }

    private void DeleteProduct()
    {
        if (SelectedProduct is null) return;
        var name = SelectedProduct.Name;
        Products.Remove(SelectedProduct);
        SelectedProduct = null;
        ApplyFilter();
        StatusMessage = $"Deleted \"{name}\"";
    }

    private void RecalculateStats()
    {
        TotalProducts  = Products.Count;
        LowStockCount  = Products.Count(p => p.Stock <= 10);
        TotalValue     = Products.Sum(p => p.Stock * p.Price);
    }

    // ── INotifyPropertyChanged ───────────────────────────────────────────────
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
