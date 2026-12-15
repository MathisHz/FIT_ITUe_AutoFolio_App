# VUT FIT - User Interface Programming (ITUe) - AutoFolio

**Academic Year**: 2026/2027, winter semester  
**Author**: Mathis Hernandez *(xhernam00, 295585)*  
**Github** : https://github.com/MathisHz/FIT_ITUe_AutoFolio_App

Windows desktop application built with **C# / WPF (.NET 8)** following the **MVVM** architecture, designed to manage a portfolio of photographed vehicles (car spotting).

<p align="center"> <img src=autofolio_interface.png alt="AutoFolio Interface Screenshot" width="60%"> </p>

---

## Features

### Gallery, Sorting & Search
- **Grouped gallery view** displaying vehicle cards.
- **Dynamic sorting** (ascending or descending) by:
  - Photo date (`Photo date`)
  - Brand (`Brand`)
  - Vehicle country of origin (`Vehicle country`)
  - Photo country (`Photo country`)
  - Photo city (`Photo city`)
  - Production year (`Production year`)
- **Real-time search by model** (with a clear button).
- **Favorites management**: star toggle (`★` / `☆`) on each card and in the detail view, plus a dedicated favorites-only filter.

### Detail View & Editing
- **Vehicle detail view** (photo, full details, location, formatted spot date).
- **Direct description editing** and **missing picture upload** from the detail view (supported formats: `.png`, `.jpg`, `.jpeg`, `.bmp`, `.webp`).
- **Right-side editor panel** to:
  - **Add** a new vehicle
  - **Edit** a vehicle in place with automatic saving
  - **Duplicate** an existing vehicle
  - **Validate** inputs:
    - Production year between `1886` and `current year + 1`
    - Spot date in `dd/MM/yyyy` format between `01/01/1950` and today
- **Automatic brand-to-country mapping** using a built-in dictionary.

### Deletion & Bin
- **Deletion with confirmation** directly on the card (empty, unedited vehicles are discarded directly instead of moving to the bin).
- **Full bin management**:
  - Restore a single vehicle or restore all
  - Permanently delete a vehicle
  - Empty the entire bin

---

## Sample Data

Data is stored **in memory** (no persistent database). On startup, the service loads 8 sample vehicles along with their images from `AutoFolio/Pictures/`:

- Alpine A110 (1973) — *Avignon, France* (Favorite)
- Lancia Delta HF Integrale (1987) — *Avignon, France*
- Lancia Delta HF Integrale (1987, rally) — *Avignon, France*
- BMW Isetta (1955) — *Munich, Germany*
- BMW M3 GTR E46 (2002) — *Munich, Germany* (Favorite)
- Lotus Exige Cup (2016) — *Pertuis, France*
- Lotus Emira (2021) — *Brno, Czech Republic*
- Audi R8 (2006) — *Brno, Czech Republic*

---

## Project Architecture

```text
Project_AutoFolio9/
├── AutoFolio.sln
├── readme.txt
└── AutoFolio/
    ├── AutoFolio.csproj
    ├── App.xaml / App.xaml.cs
    ├── Models/
    │   └── Vehicle.cs                # Data model and display properties
    ├── Services/
    │   ├── IPortfolioService.cs      # Service interface
    │   └── PortfolioService.cs       # CRUD, sorting, filtering, favorites, and bin logic
    ├── ViewModels/
    │   ├── MainViewModel.cs          # Gallery, search, sorting, favorites, and bin logic
    │   ├── VehicleEditorViewModel.cs # Right-side add/edit/validation panel logic
    │   └── RelayCommand.cs           # ICommand implementation for MVVM bindings
    ├── Views/
    │   ├── MainWindow.xaml(.cs)      # Main window, gallery, detail view, and bin
    │   └── VehicleEditorView.xaml(.cs) # Side editor panel view
    └── Pictures/                     # Sample images copied to the output directory on build
```

---

## Requirements

- **Operating System**: Windows 10 or Windows 11
- **SDK**: [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) with **WPF** support (Windows Desktop Runtime)

---

## Build and Launch

### Option 1: Using Visual Studio
1. Open `AutoFolio.sln` in **Visual Studio 2022**.
2. Build the solution (`Ctrl+Shift+B`).
3. Run the application (`F5` or click *Start*).

### Option 2: Using the Command Line (PowerShell / CMD)
From the root folder containing `AutoFolio.sln`:

```powershell
# Build the project
dotnet build AutoFolio/AutoFolio.csproj

# Launch the application
dotnet run --project AutoFolio/AutoFolio.csproj
```

---

## Authors and Task Allocation

| Author | Main Files | Features |
| :--- | :--- | :--- |
| **Mathis Hernandez** (`xhernam00`, 295585) | `Models/Vehicle.cs`, `Services/IPortfolioService.cs`, `Services/PortfolioService.cs`, `ViewModels/VehicleEditorViewModel.cs`, `ViewModels/RelayCommand.cs`, `Views/VehicleEditorView.xaml` | Right-side vehicle editor form, adding a vehicle, in-place editing and date/year validation, vehicle duplication, deletion with confirmation (moving to bin), direct description editing and missing picture upload in the detail view. |
| **Etienne Martel** (`xmartee00`, 294535) | `ViewModels/MainViewModel.cs`, `Views/MainWindow.xaml`, sorting/favorites/bin logic in `PortfolioService.cs` and `Vehicle.cs` | General user interface and gallery layout, sorting by characteristic and ascending/descending order, vehicle detail view, favorites management (card toggle and favorites filter), search by model, bin implementation (single restore, restore all, permanent delete, empty bin). |
