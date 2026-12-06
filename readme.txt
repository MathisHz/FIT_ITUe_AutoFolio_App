AutoFolio - ITUe Project (2026-2027)

Authors and Task Allocation:
- Mathis Hernandez (xhernam00, 295585):
  * Main files: Models/Vehicle.cs, Services/IPortfolioService.cs, Services/PortfolioService.cs, ViewModels/VehicleEditorViewModel.cs, ViewModels/RelayCommand.cs, Views/VehicleEditorView.xaml
  * Features: Right-side vehicle editor form, adding a vehicle, in-place vehicle editing and date/year validation, vehicle duplication, vehicle deletion with confirmation (moving to bin), direct description editing and missing picture upload in the detail view.

- Etienne Martel (xmartee00, 294535):
  * Main files: ViewModels/MainViewModel.cs, Views/MainWindow.xaml (plus sorting/favorites/bin logic in PortfolioService.cs and Vehicle.cs)
  * Features: General user interface and gallery layout, sorting by characteristic and ascending/descending order, vehicle detail view, favorites management (card toggle and favorites filter), search by model, bin implementation (single restore, restore all, permanent delete, empty bin).

Requirements:
- Operating System: Windows 10 or Windows 11
- Framework: .NET 8.0 SDK with WPF (Windows Desktop Runtime)

How to Build and Launch:
Option 1 - Using Visual Studio:
  1. Open AutoFolio.sln in Visual Studio 2022.
  2. Build the solution (Ctrl+Shift+B) and press F5 (or click Start) to launch the application.

Option 2 - Using the Command Line (PowerShell / CMD):
  1. Open a terminal in the root folder containing AutoFolio.sln.
  2. Build the project:
     dotnet build AutoFolio/AutoFolio.csproj
  3. Launch the application:
     dotnet run --project AutoFolio/AutoFolio.csproj
