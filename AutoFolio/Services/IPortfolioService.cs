// Authors : Mathis Hernandez (xhernam00, 295585) and Etienne Martel (xmartee00, 294535)
// Interface for the backend portfolio service

using System;
using System.Collections.Generic;
using AutoFolio.Models;

namespace AutoFolio.Services
{
    public interface IPortfolioService
    {
        // Functions for data handling : Mathis HERNANDEZ (xhernam00, 295585)
        Dictionary<string, string> GetBrandCountries();
        string GetCountryForBrand(string brand);
        bool IsValidProductionYear(int year);
        bool IsValidSpotDate(DateTime date);
        Vehicle GetVehicleById(int id);
        Vehicle CreateNewVehicle();
        Vehicle DuplicateVehicle(int id);
        void AddVehicle(Vehicle vehicle);
        bool UpdateVehicle(Vehicle vehicle);
        void DeleteVehicle(int id);

        // Functions for sorting, favorites and bin actions : Etienne Martel (xmartee00, 294535)
        List<Vehicle> GetVehicles(string sortBy, string order, string searchQuery, bool favoritesOnly);
        void ToggleFavorite(int id);
        string GetCategoryForVehicle(Vehicle v, string sortBy);
        List<Vehicle> GetDeletedVehicles();
        void RestoreVehicle(int id);
        void RestoreAllVehicles();
        void PermanentlyDeleteVehicle(int id);
        void EmptyBin();
    }
}
