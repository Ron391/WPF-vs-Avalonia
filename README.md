# InventoryPro — WPF vs Avalonia UI Demo
### VectoArt — WPF vs Avalonia UI 2025

This solution accompanies the YouTube video **"WPF vs Avalonia UI in 2025 — Which Should You Use?"**
on the [VectoArt channel](https://youtube.com/@vectoart).

---

## Solution Structure

```
InventoryPro.sln
├── InventoryPro.Shared          ← Shared domain layer (Product, RelayCommand)
│   └── Models/
│       ├── Product.cs           ← INotifyPropertyChanged model
│       └── RelayCommand.cs      ← Framework-agnostic ICommand
│
├── InventoryPro.WPF             ← WPF project (Windows only, net8.0-windows)
│   ├── Assets/Themes.xaml       ← ResourceDictionary with styles
│   ├── ViewModels/MainViewModel.cs   ← Standard INotifyPropertyChanged
│   └── Views/MainWindow.xaml    ← WPF XAML markup
│
└── InventoryPro.Avalonia        ← Avalonia project (cross-platform, net8.0)
    ├── Assets/Themes.axaml      ← Avalonia Styles with class selectors
    ├── ViewModels/MainViewModel.cs   ← ReactiveUI (ReactiveObject)
    └── Views/MainWindow.axaml   ← Avalonia XAML markup (.axaml extension)
```

---

## Key Differences Demonstrated

| Feature              | WPF                             | Avalonia                           |
|----------------------|---------------------------------|------------------------------------|
| File extension       | `.xaml`                         | `.axaml`                           |
| Theme system         | `ResourceDictionary`            | `Styles` with CSS-like selectors   |
| Style targeting      | `x:Key` + `Style={StaticResource}` | `Classes="accent"` attribute    |
| ViewModel base       | `INotifyPropertyChanged` (manual) | `ReactiveObject` (ReactiveUI)    |
| Commands             | `RelayCommand` / `ICommand`     | `ReactiveCommand<Unit, Unit>`      |
| Entry point          | `App.xaml` + `StartupUri`       | `Program.cs` + `AppBuilder`        |
| Namespace            | `System.Windows`                | `Avalonia.Controls`                |
| DataTrigger          | Built-in `DataTrigger`          | Converters or compiled bindings    |
| Platform support     | Windows only                    | Windows, Linux, macOS, WASM, iOS, Android |

---

## Running the Projects

### WPF
```
dotnet run --project InventoryPro.WPF
```
> Requires Windows + .NET 8 SDK

### Avalonia
```
dotnet run --project InventoryPro.Avalonia
```
> Runs on Windows, Linux, or macOS with .NET 8 SDK

---

## Prerequisites
- .NET 8 SDK
- Visual Studio 2022 v17.8+ **or** JetBrains Rider 2024+
- For Avalonia: install the **Avalonia for Visual Studio** extension for XAML previewer support

---

*Built without third-party UI libraries — VectoArt channel philosophy.*
