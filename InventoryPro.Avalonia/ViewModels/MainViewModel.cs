using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
using ReactiveUI;
using InventoryPro.Shared.Models;

namespace InventoryPro.Avalonia.ViewModels;

/// <summary>
/// ViewModel for the Avalonia InventoryPro dashboard.
///
/// KEY DIFFERENCE from WPF: We inherit ReactiveObject instead of implementing
/// INotifyPropertyChanged manually. ReactiveUI's [ObservableAsProperty] and
/// this.WhenAnyValue() replace WPF's UpdateSourceTrigger and DataTriggers.
///
/// The actual business logic is IDENTICAL to the WPF ViewModel —
/// reinforcing the point that XAML frameworks share the same C# layer.
/// </summary>
public class MainViewModel : ReactiveObject
{
    // ── Backing fields (ReactiveUI uses this.RaiseAndSetIfChanged) ───────────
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
            this.RaiseAndSetIfChanged(ref _searchText, value);
            ApplyFilter();
        }
    }

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set => this.RaiseAndSetIfChanged(ref _selectedProduct, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => this.RaiseAndSetIfChanged(ref _statusMessage, value);
    }

    public int TotalProducts
    {
        get => _totalProducts;
        set => this.RaiseAndSetIfChanged(ref _totalProducts, value);
    }

    public int LowStockCount
    {
        get => _lowStockCount;
        set => this.RaiseAndSetIfChanged(ref _lowStockCount, value);
    }

    public decimal TotalValue
    {
        get => _totalValue;
        set => this.RaiseAndSetIfChanged(ref _totalValue, value);
    }

    // ── Commands (ReactiveUI style) ──────────────────────────────────────────
    // ReactiveCommand replaces RelayCommand — built-in CanExecute observables,
    // async support, and ThrownExceptions stream for error handling.
    public ReactiveCommand<Unit, Unit> AddProductCommand { get; }
    public ReactiveCommand<Unit, Unit> DeleteProductCommand { get; }
    public ReactiveCommand<Unit, Unit> RefreshCommand { get; }

    // ── Constructor ──────────────────────────────────────────────────────────
    public MainViewModel()
    {
        // CanExecute driven by an IObservable<bool> — no manual CanExecuteChanged needed
        // Disambiguate WhenAnyValue overload by projecting with Select
        var canDelete = this.WhenAnyValue(x => x.SelectedProduct).Select(p => p != null);

        AddProductCommand    = ReactiveCommand.Create(AddProduct);
        DeleteProductCommand = ReactiveCommand.Create(DeleteProduct, canDelete);
        RefreshCommand       = ReactiveCommand.Create(LoadSeedData);

        LoadSeedData();
    }

    // ── Methods ──────────────────────────────────────────────────────────────
    private void LoadSeedData()
    {
        Products.Clear();

        var seed = new List<Product>
        {
            new() { Id=1, Name="Wireless Keyboard",     Category="Peripherals",  Stock=42,  Price=79.99m  },
            new() { Id=2, Name="USB-C Hub 7-Port",      Category="Accessories",  Stock=7,   Price=49.99m  },
            new() { Id=3, Name="27\" 4K Monitor",       Category="Displays",     Stock=0,   Price=549.00m },
            new() { Id=4, Name="Mechanical Mouse",      Category="Peripherals",  Stock=28,  Price=89.99m  },
            new() { Id=5, Name="NVMe SSD 1TB",          Category="Storage",      Stock=15,  Price=119.99m },
            new() { Id=6, Name="Laptop Stand Aluminium",Category="Accessories",  Stock=3,   Price=34.99m  },
            new() { Id=7, Name="Webcam 4K 60fps",       Category="Peripherals",  Stock=9,   Price=149.99m },
            new() { Id=8, Name="Desk Lamp LED",         Category="Lighting",     Stock=22,  Price=44.99m  },
        };

        foreach (var p in seed) Products.Add(p);
        ApplyFilter();
        RecalculateStats();
        StatusMessage = $"Loaded {Products.Count} products  •  Avalonia Edition";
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
            Id       = next,
            Name     = $"New Product {next}",
            Category = "Uncategorised",
            Stock    = 10,
            Price    = 9.99m
        };
        Products.Add(p);
        ApplyFilter();
        SelectedProduct = p;
        StatusMessage   = $"Added \"{p.Name}\"";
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
        TotalProducts = Products.Count;
        LowStockCount = Products.Count(p => p.Stock <= 10);
        TotalValue    = Products.Sum(p => p.Stock * p.Price);
    }
}
