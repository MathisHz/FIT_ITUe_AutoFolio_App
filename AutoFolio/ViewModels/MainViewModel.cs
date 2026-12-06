// Authors : Etienne Martel (xmartee00, 294535) and Mathis Hernandez (xhernam00, 295585)
// Main ViewModel connecting MainWindow to the PortfolioService backend

using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using AutoFolio.Models;
using AutoFolio.Services;

namespace AutoFolio.ViewModels
{
    public class VehicleGroup
    {
        public string CategoryTitle { get; set; }
        public ObservableCollection<VehicleCardItem> Vehicles { get; set; }
    }

    public class VehicleCardItem : INotifyPropertyChanged
    {
        private bool isBeingEdited;
        private bool isConfirmingDelete;

        public Vehicle Vehicle { get; set; }

        // Card edit highlight and delete confirmation
        // Author : Mathis Hernandez (xhernam00, 295585)
        public bool IsBeingEdited
        {
            get { return isBeingEdited; }
            set { isBeingEdited = value; OnPropertyChanged("IsBeingEdited"); }
        }

        public bool IsConfirmingDelete
        {
            get { return isConfirmingDelete; }
            set
            {
                isConfirmingDelete = value;
                OnPropertyChanged("IsConfirmingDelete");
                OnPropertyChanged("DeleteButtonText");
            }
        }

        public string DeleteButtonText
        {
            get
            {
                if (isConfirmingDelete)
                    return "CONFIRM DELETING";
                return "Delete";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }

    public class MainViewModel : INotifyPropertyChanged
    {
        // Fields, properties and commands for general UI, sorting, search, favorites and bin
        // Author : Etienne Martel (xmartee00, 294535)

        private IPortfolioService service = new PortfolioService();

        private bool isDetailViewVisible = false;
        private bool isBinVisible = false;
        private bool showFavoritesOnly = false;
        private Vehicle selectedVehicle;
        private string selectedSortBy = "Photo date";
        private string selectedOrder = "Descending";
        private string searchQuery = "";

        public ObservableCollection<VehicleGroup> VehicleGroups { get; set; }
        public ObservableCollection<Vehicle> DeletedVehicles { get; set; }
        public List<string> SortByOptions { get; set; }
        public List<string> OrderOptions { get; set; }

        public bool IsDetailViewVisible
        {
            get { return isDetailViewVisible; }
            set
            {
                isDetailViewVisible = value;
                OnPropertyChanged("IsDetailViewVisible");
                OnPropertyChanged("IsMainViewVisible");
            }
        }

        public bool IsMainViewVisible
        {
            get { return !isDetailViewVisible; }
        }

        public bool IsBinVisible
        {
            get { return isBinVisible; }
            set { isBinVisible = value; OnPropertyChanged("IsBinVisible"); }
        }

        public bool IsBinEmpty
        {
            get { return DeletedVehicles.Count == 0; }
        }

        public bool HasDeletedVehicles
        {
            get { return DeletedVehicles.Count > 0; }
        }

        public bool ShowFavoritesOnly
        {
            get { return showFavoritesOnly; }
            set
            {
                showFavoritesOnly = value;
                OnPropertyChanged("ShowFavoritesOnly");
                IsDetailViewVisible = false;
                RefreshList();
            }
        }

        public Vehicle SelectedVehicle
        {
            get { return selectedVehicle; }
            set { selectedVehicle = value; OnPropertyChanged("SelectedVehicle"); }
        }

        public string SelectedSortBy
        {
            get { return selectedSortBy; }
            set
            {
                selectedSortBy = value;
                OnPropertyChanged("SelectedSortBy");
                IsDetailViewVisible = false;
                RefreshList();
            }
        }

        public string SelectedOrder
        {
            get { return selectedOrder; }
            set
            {
                selectedOrder = value;
                OnPropertyChanged("SelectedOrder");
                IsDetailViewVisible = false;
                RefreshList();
            }
        }

        public string SearchQuery
        {
            get { return searchQuery; }
            set
            {
                searchQuery = value;
                OnPropertyChanged("SearchQuery");
                OnPropertyChanged("HasSearchQuery");
                OnPropertyChanged("ShowSearchPlaceholder");
                IsDetailViewVisible = false;
                RefreshList();
            }
        }

        public bool HasSearchQuery { get { return !string.IsNullOrEmpty(searchQuery); } }
        public bool ShowSearchPlaceholder { get { return string.IsNullOrEmpty(searchQuery); } }
        public bool HasNoMatchingVehicles { get { return VehicleGroups.Count == 0; } }

        public ICommand OpenBinCommand { get; set; }
        public ICommand CloseBinCommand { get; set; }
        public ICommand RestoreVehicleCommand { get; set; }
        public ICommand RestoreAllCommand { get; set; }
        public ICommand PermanentlyDeleteVehicleCommand { get; set; }
        public ICommand EmptyBinCommand { get; set; }
        public ICommand ToggleFavoritesFilterCommand { get; set; }
        public ICommand ToggleFavoriteCommand { get; set; }
        public ICommand ToggleSelectedFavoriteCommand { get; set; }
        public ICommand ClearSearchCommand { get; set; }
        public ICommand SelectVehicleCommand { get; set; }
        public ICommand BackToMainPageCommand { get; set; }

        // Fields, properties and commands for vehicle editing, creation, deletion and detail edits
        // Author : Mathis Hernandez (xhernam00, 295585)

        private string detailDescription = "";
        private bool isLoadingDetail = false;

        public VehicleEditorViewModel Editor { get; set; }

        public string DetailDescription
        {
            get { return detailDescription; }
            set
            {
                detailDescription = value;
                OnPropertyChanged("DetailDescription");
                OnPropertyChanged("ShowDetailDescPlaceholder");
                if (!isLoadingDetail)
                {
                    SaveDetailDescription();
                }
            }
        }

        public bool ShowDetailDescPlaceholder { get { return string.IsNullOrEmpty(detailDescription); } }

        public ICommand CreateVehicleCommand { get; set; }
        public ICommand OpenEditPanelCommand { get; set; }
        public ICommand UploadDetailImageCommand { get; set; }
        public ICommand DeleteVehicleCommand { get; set; }

        public MainViewModel()
        {
            VehicleGroups = new ObservableCollection<VehicleGroup>();
            DeletedVehicles = new ObservableCollection<Vehicle>();
            Editor = new VehicleEditorViewModel(service, this);

            SortByOptions = new List<string> { "Photo date", "Production year", "Brand", "Vehicle country", "Photo city", "Photo country" };
            OrderOptions = new List<string> { "Descending", "Ascending" };

            OpenBinCommand = new RelayCommand(OpenBin);
            CloseBinCommand = new RelayCommand(CloseBin);
            RestoreVehicleCommand = new RelayCommand(RestoreVehicle);
            RestoreAllCommand = new RelayCommand(RestoreAllVehicles);
            PermanentlyDeleteVehicleCommand = new RelayCommand(PermanentlyDeleteVehicle);
            EmptyBinCommand = new RelayCommand(EmptyBin);
            ToggleFavoritesFilterCommand = new RelayCommand(ToggleFavoritesFilter);
            ToggleFavoriteCommand = new RelayCommand(ToggleFavorite);
            ToggleSelectedFavoriteCommand = new RelayCommand(ToggleSelectedFavorite);
            ClearSearchCommand = new RelayCommand(ClearSearch);
            SelectVehicleCommand = new RelayCommand(SelectVehicle);
            BackToMainPageCommand = new RelayCommand(BackToMainPage);

            CreateVehicleCommand = new RelayCommand(CreateVehicle);
            OpenEditPanelCommand = new RelayCommand(OpenEditPanel);
            UploadDetailImageCommand = new RelayCommand(UploadDetailImage);
            DeleteVehicleCommand = new RelayCommand(DeleteVehicle);

            RefreshList();
            RefreshDeletedList();
        }

        // Gallery display, detail view and search
        // Author : Etienne Martel (xmartee00, 294535)

        public void RefreshList()
        {
            VehicleGroups.Clear();
            List<Vehicle> listFromBackend = service.GetVehicles(SelectedSortBy, SelectedOrder, SearchQuery, ShowFavoritesOnly);

            foreach (Vehicle v in listFromBackend)
            {
                string category = service.GetCategoryForVehicle(v, SelectedSortBy);
                VehicleGroup group = null;

                for (int i = 0; i < VehicleGroups.Count; i++)
                {
                    if (VehicleGroups[i].CategoryTitle == category)
                    {
                        group = VehicleGroups[i];
                        break;
                    }
                }

                if (group == null)
                {
                    group = new VehicleGroup();
                    group.CategoryTitle = category;
                    group.Vehicles = new ObservableCollection<VehicleCardItem>();
                    VehicleGroups.Add(group);
                }

                VehicleCardItem item = new VehicleCardItem();
                item.Vehicle = v;
                item.IsBeingEdited = (v.Id == Editor.EditingVehicleId);
                group.Vehicles.Add(item);
            }

            OnPropertyChanged("HasNoMatchingVehicles");
        }

        private void UpdateCardHighlights()
        {
            foreach (VehicleGroup g in VehicleGroups)
            {
                foreach (VehicleCardItem item in g.Vehicles)
                {
                    item.IsConfirmingDelete = false;
                    item.IsBeingEdited = (item.Vehicle.Id == Editor.EditingVehicleId);
                }
            }
        }

        private void SelectVehicle(object parameter)
        {
            VehicleCardItem card = (VehicleCardItem)parameter;

            if (Editor.EditingVehicleId != -1 && Editor.EditingVehicleId != card.Vehicle.Id)
            {
                Editor.CloseEditor();
            }
            UpdateCardHighlights();

            SelectedVehicle = service.GetVehicleById(card.Vehicle.Id);
            LoadDetailFields();
            IsDetailViewVisible = true;
        }

        private void BackToMainPage(object parameter)
        {
            IsDetailViewVisible = false;
        }

        private void ClearSearch(object parameter)
        {
            SearchQuery = "";
        }

        // Favorites management
        // Author : Etienne Martel (xmartee00, 294535)

        private void ToggleFavoritesFilter(object parameter)
        {
            ShowFavoritesOnly = !ShowFavoritesOnly;
        }

        private void ToggleFavorite(object parameter)
        {
            VehicleCardItem card = (VehicleCardItem)parameter;
            int id = card.Vehicle.Id;
            service.ToggleFavorite(id);
            if (IsDetailViewVisible && SelectedVehicle.Id == id)
            {
                SelectedVehicle = service.GetVehicleById(id);
            }
            RefreshList();
        }

        private void ToggleSelectedFavorite(object parameter)
        {
            int id = SelectedVehicle.Id;
            service.ToggleFavorite(id);
            SelectedVehicle = service.GetVehicleById(id);
            RefreshList();
        }

        // Bin management (open, close, restore, permanent delete, empty bin)
        // Author : Etienne Martel (xmartee00, 294535)

        private void RefreshDeletedList()
        {
            DeletedVehicles.Clear();
            foreach (Vehicle v in service.GetDeletedVehicles())
            {
                DeletedVehicles.Add(v);
            }
            OnPropertyChanged("IsBinEmpty");
            OnPropertyChanged("HasDeletedVehicles");
        }

        private void OpenBin(object parameter)
        {
            Editor.CloseEditor();
            UpdateCardHighlights();
            IsDetailViewVisible = false;
            IsBinVisible = true;
            RefreshDeletedList();
        }

        private void CloseBin(object parameter)
        {
            IsBinVisible = false;
        }

        private void RestoreVehicle(object parameter)
        {
            Vehicle v = (Vehicle)parameter;
            service.RestoreVehicle(v.Id);
            RefreshList();
            RefreshDeletedList();
        }

        private void RestoreAllVehicles(object parameter)
        {
            service.RestoreAllVehicles();
            RefreshList();
            RefreshDeletedList();
        }

        private void PermanentlyDeleteVehicle(object parameter)
        {
            Vehicle v = (Vehicle)parameter;
            service.PermanentlyDeleteVehicle(v.Id);
            RefreshDeletedList();
        }

        private void EmptyBin(object parameter)
        {
            service.EmptyBin();
            RefreshDeletedList();
        }

        // Vehicle creation, editing, duplication and deletion
        // Author : Mathis Hernandez (xhernam00, 295585)

        private void CreateVehicle(object parameter)
        {
            SearchQuery = "";
            ShowFavoritesOnly = false;
            IsBinVisible = false;
            IsDetailViewVisible = false;
            Vehicle created = service.CreateNewVehicle();
            Editor.LoadVehicle(created);
            RefreshList();
        }

        private void OpenEditPanel(object parameter)
        {
            VehicleCardItem card = (VehicleCardItem)parameter;
            IsBinVisible = false;
            Vehicle fresh = service.GetVehicleById(card.Vehicle.Id);
            Editor.LoadVehicle(fresh);
            UpdateCardHighlights();
        }

        public void OnVehicleModified()
        {
            if (IsDetailViewVisible)
            {
                SelectedVehicle = service.GetVehicleById(SelectedVehicle.Id);
                LoadDetailFields();
            }
            RefreshList();
        }

        public void OnVehicleDuplicated(Vehicle copy)
        {
            if (IsDetailViewVisible)
            {
                SelectedVehicle = copy;
                LoadDetailFields();
            }
            RefreshList();
        }

        private void DeleteVehicle(object parameter)
        {
            VehicleCardItem card = (VehicleCardItem)parameter;

            if (!card.IsConfirmingDelete)
            {
                UpdateCardHighlights();
                card.IsConfirmingDelete = true;
            }
            else
            {
                if (Editor.EditingVehicleId == card.Vehicle.Id)
                {
                    Editor.CloseEditor();
                }
                service.DeleteVehicle(card.Vehicle.Id);
                RefreshList();
                RefreshDeletedList();
            }
        }

        // Direct editing in the card detail view (description and image upload)
        // Author : Mathis Hernandez (xhernam00, 295585)

        private void LoadDetailFields()
        {
            isLoadingDetail = true;
            DetailDescription = SelectedVehicle.Description;
            isLoadingDetail = false;
        }

        private void UploadDetailImage(object parameter)
        {
            if (SelectedVehicle.HasImage) return;
            string path = Editor.OpenImageDialog();
            if (path == null) return;

            Vehicle updated = CopyVehicle(SelectedVehicle);
            updated.ImagePath = path;
            ApplyDetailUpdate(updated);
        }

        private void SaveDetailDescription()
        {
            Vehicle updated = CopyVehicle(SelectedVehicle);
            updated.Description = detailDescription.Trim();
            ApplyDetailUpdate(updated);
        }

        private Vehicle CopyVehicle(Vehicle source)
        {
            Vehicle copy = new Vehicle();
            copy.Id = source.Id;
            copy.Brand = source.Brand;
            copy.Model = source.Model;
            copy.ProductionYear = source.ProductionYear;
            copy.SpotDate = source.SpotDate;
            copy.Country = source.Country;
            copy.City = source.City;
            copy.Description = source.Description;
            copy.ImagePath = source.ImagePath;
            copy.IsFavorite = source.IsFavorite;
            return copy;
        }

        private void ApplyDetailUpdate(Vehicle updated)
        {
            if (service.UpdateVehicle(updated))
            {
                SelectedVehicle = service.GetVehicleById(updated.Id);
                if (Editor.EditingVehicleId == updated.Id)
                {
                    Editor.LoadVehicle(SelectedVehicle);
                }
                RefreshList();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
