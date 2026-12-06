// Author : Mathis Hernandez (xhernam00, 295585)
// ViewModel for the right-side panel used to add, edit or duplicate a vehicle

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Input;
using Microsoft.Win32;
using AutoFolio.Models;
using AutoFolio.Services;

namespace AutoFolio.ViewModels
{
    public class VehicleEditorViewModel : INotifyPropertyChanged
    {
        private IPortfolioService service;
        private MainViewModel mainViewModel;

        private int editingVehicleId = -1;
        private bool isLoading = false;

        private string editBrand;
        private string editModel = "";
        private string editYear = "";
        private DateTime? editSpotDate;
        private string editCountry;
        private string editCity = "";
        private string editDescription = "";
        private string editImagePath;

        private bool hasYearError = false;
        private string yearErrorMessage = "";
        private bool hasDateError = false;
        private string dateErrorMessage = "";

        public Dictionary<string, string> BrandCountries { get; set; }
        public List<string> YearOptions { get; set; }
        public List<string> CountryOptions { get; set; }

        public int EditingVehicleId
        {
            get { return editingVehicleId; }
        }

        public bool IsVisible
        {
            get { return editingVehicleId != -1; }
        }

        public string EditBrand
        {
            get { return editBrand; }
            set
            {
                editBrand = value;
                OnPropertyChanged("EditBrand");
                OnPropertyChanged("ShowBrandPlaceholder");
                SaveEditedVehicle();
            }
        }

        public string EditModel
        {
            get { return editModel; }
            set
            {
                editModel = value;
                OnPropertyChanged("EditModel");
                OnPropertyChanged("ShowModelPlaceholder");
                SaveEditedVehicle();
            }
        }

        public string EditYear
        {
            get { return editYear; }
            set
            {
                editYear = value;
                OnPropertyChanged("EditYear");
                OnPropertyChanged("ShowYearPlaceholder");
                if (isLoading) return;

                if (string.IsNullOrEmpty(editYear))
                {
                    HasYearError = false;
                    YearErrorMessage = "";
                    SaveEditedVehicle();
                    return;
                }

                int parsedYear;
                if (int.TryParse(editYear, out parsedYear) && service.IsValidProductionYear(parsedYear))
                {
                    HasYearError = false;
                    YearErrorMessage = "";
                    SaveEditedVehicle();
                }
                else
                {
                    HasYearError = true;
                    YearErrorMessage = "Invalid year (1886-" + (DateTime.Now.Year + 1) + ")";
                }
            }
        }

        public DateTime? EditSpotDate
        {
            get { return editSpotDate; }
            set
            {
                editSpotDate = value;
                OnPropertyChanged("EditSpotDate");
                if (isLoading) return;

                if (editSpotDate == null)
                {
                    HasDateError = false;
                    DateErrorMessage = "";
                    return;
                }

                if (service.IsValidSpotDate(editSpotDate.Value))
                {
                    HasDateError = false;
                    DateErrorMessage = "";
                    SaveEditedVehicle();
                }
                else
                {
                    HasDateError = true;
                    DateErrorMessage = "Invalid date (1950-today)";
                }
            }
        }

        public string EditCountry
        {
            get { return editCountry; }
            set
            {
                editCountry = value;
                OnPropertyChanged("EditCountry");
                OnPropertyChanged("ShowCountryPlaceholder");
                SaveEditedVehicle();
            }
        }

        public string EditCity
        {
            get { return editCity; }
            set
            {
                editCity = value;
                OnPropertyChanged("EditCity");
                OnPropertyChanged("ShowCityPlaceholder");
                SaveEditedVehicle();
            }
        }

        public string EditDescription
        {
            get { return editDescription; }
            set
            {
                editDescription = value;
                OnPropertyChanged("EditDescription");
                SaveEditedVehicle();
            }
        }

        public string EditImagePath
        {
            get { return editImagePath; }
            set
            {
                editImagePath = value;
                OnPropertyChanged("EditImagePath");
                OnPropertyChanged("HasEditImage");
                OnPropertyChanged("HasNoEditImage");
            }
        }

        public bool ShowBrandPlaceholder { get { return string.IsNullOrEmpty(editBrand); } }
        public bool ShowModelPlaceholder { get { return string.IsNullOrEmpty(editModel); } }
        public bool ShowYearPlaceholder { get { return string.IsNullOrEmpty(editYear); } }
        public bool ShowCountryPlaceholder { get { return string.IsNullOrEmpty(editCountry); } }
        public bool ShowCityPlaceholder { get { return string.IsNullOrEmpty(editCity); } }
        public bool HasEditImage { get { return !string.IsNullOrEmpty(editImagePath); } }
        public bool HasNoEditImage { get { return string.IsNullOrEmpty(editImagePath); } }

        public bool HasYearError
        {
            get { return hasYearError; }
            set { hasYearError = value; OnPropertyChanged("HasYearError"); }
        }

        public string YearErrorMessage
        {
            get { return yearErrorMessage; }
            set { yearErrorMessage = value; OnPropertyChanged("YearErrorMessage"); }
        }

        public bool HasDateError
        {
            get { return hasDateError; }
            set { hasDateError = value; OnPropertyChanged("HasDateError"); }
        }

        public string DateErrorMessage
        {
            get { return dateErrorMessage; }
            set { dateErrorMessage = value; OnPropertyChanged("DateErrorMessage"); }
        }

        public ICommand UploadImageCommand { get; set; }
        public ICommand RemoveImageCommand { get; set; }
        public ICommand CloseEditorCommand { get; set; }
        public ICommand DuplicateVehicleCommand { get; set; }

        public VehicleEditorViewModel(IPortfolioService portfolioService, MainViewModel parentViewModel)
        {
            service = portfolioService;
            mainViewModel = parentViewModel;

            BrandCountries = service.GetBrandCountries();
            YearOptions = new List<string>();
            for (int y = DateTime.Now.Year; y >= 1950; y--)
            {
                YearOptions.Add(y.ToString());
            }

            CountryOptions = new List<string>
            {
                "Algeria", "Andorra", "Argentina", "Australia", "Austria", "Belgium", "Brazil", "Bulgaria", "Canada", "Chile",
                "China", "Colombia", "Croatia", "Cyprus", "Czech Republic", "Denmark", "Egypt", "Estonia", "Finland", "France",
                "Germany", "Greece", "Hungary", "Iceland", "India", "Indonesia", "Ireland", "Italy", "Japan", "Latvia",
                "Liechtenstein", "Lithuania", "Luxembourg", "Malaysia", "Malta", "Mexico", "Monaco", "Morocco", "Netherlands", "New Zealand",
                "Norway", "Peru", "Poland", "Portugal", "Qatar", "Romania", "Saudi Arabia", "Serbia", "Singapore", "Slovakia",
                "Slovenia", "South Africa", "South Korea", "Spain", "Sweden", "Switzerland", "Thailand", "Tunisia", "Turkey", "Ukraine",
                "United Arab Emirates", "United Kingdom", "United States", "Vietnam"
            };

            UploadImageCommand = new RelayCommand(UploadImage);
            RemoveImageCommand = new RelayCommand(RemoveImage);
            CloseEditorCommand = new RelayCommand(CloseEditorPanel);
            DuplicateVehicleCommand = new RelayCommand(DuplicateCurrentVehicle);
        }

        private void UploadImage(object parameter)
        {
            string path = OpenImageDialog();
            if (path != null)
            {
                EditImagePath = path;
                SaveEditedVehicle();
            }
        }

        private void RemoveImage(object parameter)
        {
            EditImagePath = null;
            SaveEditedVehicle();
        }

        private void CloseEditorPanel(object parameter)
        {
            CloseEditor();
            mainViewModel.OnVehicleModified();
        }

        private void DuplicateCurrentVehicle(object parameter)
        {
            Vehicle copy = service.DuplicateVehicle(editingVehicleId);
            LoadVehicle(copy);
            mainViewModel.OnVehicleDuplicated(copy);
        }

        public void LoadVehicle(Vehicle v)
        {
            editingVehicleId = v.Id;
            isLoading = true;
            HasYearError = false;
            YearErrorMessage = "";
            HasDateError = false;
            DateErrorMessage = "";

            if (string.IsNullOrEmpty(v.Brand))
                EditBrand = null;
            else
                EditBrand = v.Brand;

            EditModel = v.Model;

            if (v.ProductionYear > 0)
                EditYear = v.ProductionYear.ToString();
            else
                EditYear = "";

            DateTime parsed;
            if (DateTime.TryParseExact(v.SpotDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                EditSpotDate = parsed;
            else
                EditSpotDate = null;

            if (string.IsNullOrEmpty(v.Country))
                EditCountry = null;
            else
                EditCountry = v.Country;

            EditCity = v.City;
            EditDescription = v.Description;
            EditImagePath = v.ImagePath;

            isLoading = false;
            OnPropertyChanged("IsVisible");
        }

        public void CloseEditor()
        {
            editingVehicleId = -1;
            HasYearError = false;
            YearErrorMessage = "";
            HasDateError = false;
            DateErrorMessage = "";
            OnPropertyChanged("IsVisible");
        }

        private void SaveEditedVehicle()
        {
            if (isLoading) return;

            Vehicle current = service.GetVehicleById(editingVehicleId);

            int yearToSave = current.ProductionYear;
            int parsedYear;
            if (string.IsNullOrEmpty(editYear))
                yearToSave = 0;
            else if (int.TryParse(editYear, out parsedYear) && service.IsValidProductionYear(parsedYear))
                yearToSave = parsedYear;

            string dateStr = current.SpotDate;
            if (editSpotDate != null && service.IsValidSpotDate(editSpotDate.Value))
                dateStr = editSpotDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

            Vehicle updated = new Vehicle();
            updated.Id = editingVehicleId;
            if (editBrand != null)
                updated.Brand = editBrand;
            updated.Model = editModel.Trim();
            updated.ProductionYear = yearToSave;
            updated.SpotDate = dateStr;
            if (editCountry != null)
                updated.Country = editCountry;
            updated.City = editCity.Trim();
            updated.Description = editDescription.Trim();
            updated.ImagePath = editImagePath;
            updated.IsFavorite = current.IsFavorite;

            if (service.UpdateVehicle(updated))
            {
                mainViewModel.OnVehicleModified();
            }
        }

        public string OpenImageDialog()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image files (*.png;*.jpg;*.jpeg;*.bmp;*.webp)|*.png;*.jpg;*.jpeg;*.bmp;*.webp|All files (*.*)|*.*";
            if (dialog.ShowDialog() == true)
                return dialog.FileName;
            return null;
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
