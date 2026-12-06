// Authors : Mathis Hernandez (xhernam00, 295585) and Etienne Martel (xmartee00, 294535)
// Backend logic that stores and manages the list of vehicles

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using AutoFolio.Models;

namespace AutoFolio.Services
{
    public class PortfolioService : IPortfolioService
    {
        // Data management for the vehicles (default database, add, delete, update, date validity)
        // Author : Mathis Hernandez (xhernam00, 295585)

        private List<Vehicle> vehicles = new List<Vehicle>();
        private List<Vehicle> deletedVehicles = new List<Vehicle>();
        private Dictionary<string, string> brandCountries;
        private int nextId = 1;

        public PortfolioService()
        {
            brandCountries = new Dictionary<string, string>
            {
                { "Abarth", "Italy" }, { "Alfa Romeo", "Italy" }, { "Alpine", "France" }, { "Aston Martin", "United Kingdom" },
                { "Audi", "Germany" }, { "Bentley", "United Kingdom" }, { "BMW", "Germany" }, { "Bugatti", "France" },
                { "Cadillac", "United States" }, { "Chevrolet", "United States" }, { "Chrysler", "United States" }, { "Citroen", "France" },
                { "Cupra", "Spain" }, { "Dacia", "Romania" }, { "Dodge", "United States" }, { "DS Automobiles", "France" },
                { "Ferrari", "Italy" }, { "Fiat", "Italy" }, { "Ford", "United States" }, { "Genesis", "South Korea" },
                { "GMC", "United States" }, { "Honda", "Japan" }, { "Hyundai", "South Korea" }, { "Infiniti", "Japan" },
                { "Jaguar", "United Kingdom" }, { "Jeep", "United States" }, { "Kia", "South Korea" }, { "Koenigsegg", "Sweden" },
                { "Lamborghini", "Italy" }, { "Lancia", "Italy" }, { "Land Rover", "United Kingdom" }, { "Lexus", "Japan" },
                { "Lotus", "United Kingdom" }, { "Maserati", "Italy" }, { "Mazda", "Japan" }, { "McLaren", "United Kingdom" },
                { "Mercedes-Benz", "Germany" }, { "MG", "United Kingdom" }, { "Mini", "United Kingdom" }, { "Mitsubishi", "Japan" },
                { "Nissan", "Japan" }, { "Opel", "Germany" }, { "Pagani", "Italy" }, { "Peugeot", "France" },
                { "Polestar", "Sweden" }, { "Porsche", "Germany" }, { "Renault", "France" }, { "Rimac", "Croatia" },
                { "Rolls-Royce", "United Kingdom" }, { "Seat", "Spain" }, { "Skoda", "Czech Republic" }, { "Smart", "Germany" },
                { "Subaru", "Japan" }, { "Suzuki", "Japan" }, { "Tesla", "United States" }, { "Toyota", "Japan" },
                { "Volkswagen", "Germany" }, { "Volvo", "Sweden" }
            };

            string dir = AppDomain.CurrentDomain.BaseDirectory + "Pictures/";

            AddVehicle(new Vehicle { Brand = "Alpine", Model = "A110", ProductionYear = 1973, SpotDate = "21/03/2026", Country = "France", City = "Avignon", Description = "Spotted during the MotorPassion exposition in Avignon. Beautiful rallye car.", ImagePath = dir + "alpine_a110.jpg", IsFavorite = true });
            AddVehicle(new Vehicle { Brand = "Lancia", Model = "Delta HF Integrale", ProductionYear = 1987, SpotDate = "21/03/2026", Country = "France", City = "Avignon", Description = "Spotted during the MotorPassion exposition in Avignon. Beautiful rallye car.", ImagePath = dir + "lancia_deltahf.jpg" });
            AddVehicle(new Vehicle { Brand = "Lancia", Model = "Delta HF Integrale", ProductionYear = 1987, SpotDate = "21/03/2026", Country = "France", City = "Avignon", Description = "Spotted during the MotorPassion exposition in Avignon. Beautiful rallye car.", ImagePath = dir + "lancia_deltahfrallye.jpg" });
            AddVehicle(new Vehicle { Brand = "BMW", Model = "Isetta", ProductionYear = 1955, SpotDate = "01/11/2026", Country = "Germany", City = "Munich", Description = "Spotted in the BMW Museum.", ImagePath = dir + "bmw_isetta.jpg" });
            AddVehicle(new Vehicle { Brand = "BMW", Model = "M3 GTR (E46)", ProductionYear = 2002, SpotDate = "01/11/2026", Country = "Germany", City = "Munich", Description = "Spotted in the BMW Museum.", ImagePath = dir + "bmw_m3gtr.jpg", IsFavorite = true });
            AddVehicle(new Vehicle { Brand = "Lotus", Model = "Exige Cup", ProductionYear = 2016, SpotDate = "29/12/2025", Country = "France", City = "Pertuis", Description = "Spotted in front of the Burger King.", ImagePath = dir + "lotus_exige.jpg" });
            AddVehicle(new Vehicle { Brand = "Lotus", Model = "Emira", ProductionYear = 2021, SpotDate = "09/09/2026", Country = "Czech Republic", City = "Brno", Description = "Spotted in the city centre.", ImagePath = dir + "lotus_emira.jpg" });
            AddVehicle(new Vehicle { Brand = "Audi", Model = "R8", ProductionYear = 2006, SpotDate = "10/09/2026", Country = "Czech Republic", City = "Brno", Description = "Spotted in the city centre.", ImagePath = dir + "audi_r8.jpg" });
        }

        public Dictionary<string, string> GetBrandCountries()
        {
            return brandCountries;
        }

        public string GetCountryForBrand(string brand)
        {
            if (!string.IsNullOrEmpty(brand) && brandCountries.ContainsKey(brand))
            {
                return brandCountries[brand];
            }
            return "Unknown";
        }

        public bool IsValidProductionYear(int year)
        {
            int maxYear = DateTime.Now.Year + 1;
            if (year >= 1886 && year <= maxYear)
                return true;
            return false;
        }

        public bool IsValidSpotDate(DateTime date)
        {
            DateTime minDate = new DateTime(1950, 1, 1);
            if (date.Date >= minDate && date.Date <= DateTime.Today)
                return true;
            return false;
        }

        

        public Vehicle GetVehicleById(int id)
        {
            for (int i = 0; i < vehicles.Count; i++)
            {
                if (vehicles[i].Id == id)
                    return vehicles[i];
            }
            return null;
        }
        

        public Vehicle CreateNewVehicle()
        {
            Vehicle created = new Vehicle();
            created.SpotDate = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            AddVehicle(created);
            return created;
        }

        public Vehicle DuplicateVehicle(int id)
        {
            Vehicle original = GetVehicleById(id);

            Vehicle copy = new Vehicle();
            copy.Brand = original.Brand;
            copy.Model = original.Model;
            copy.ProductionYear = original.ProductionYear;
            copy.SpotDate = original.SpotDate;
            copy.Country = original.Country;
            copy.City = original.City;
            copy.Description = original.Description;
            copy.ImagePath = original.ImagePath;
            copy.IsFavorite = original.IsFavorite;

            AddVehicle(copy);
            return copy;
        }

        public void AddVehicle(Vehicle vehicle)
        {
            vehicle.Id = nextId;
            nextId++;
            vehicle.VehicleCountry = GetCountryForBrand(vehicle.Brand);
            vehicles.Add(vehicle);
        }

        public bool UpdateVehicle(Vehicle updatedVehicle)
        {
            if (updatedVehicle.ProductionYear != 0 && !IsValidProductionYear(updatedVehicle.ProductionYear))
                return false;

            if (!string.IsNullOrEmpty(updatedVehicle.SpotDate))
            {
                DateTime parsedDate;
                if (!DateTime.TryParseExact(updatedVehicle.SpotDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                    return false;
                if (!IsValidSpotDate(parsedDate))
                    return false;
            }

            updatedVehicle.VehicleCountry = GetCountryForBrand(updatedVehicle.Brand);

            for (int i = 0; i < vehicles.Count; i++)
            {
                if (vehicles[i].Id == updatedVehicle.Id)
                {
                    vehicles[i] = updatedVehicle;
                    return true;
                }
            }
            return false;
        }
        public void DeleteVehicle(int id)
        {
            for (int i = 0; i < vehicles.Count; i++)
            {
                if (vehicles[i].Id == id)
                {
                    // if a vehicle that was just added and not edited is deleted, it doesn't show up in the bin
                    // if it was edited (not a missclick), it is added to the bin
                    if (!IsEmptyVehicle(vehicles[i]))
                    {
                        deletedVehicles.Insert(0, vehicles[i]);
                    }
                    vehicles.RemoveAt(i);
                    break;
                }
            }
        }

        
        private bool IsEmptyVehicle(Vehicle v)
        {
            if (!string.IsNullOrEmpty(v.Brand)) return false;
            if (!string.IsNullOrEmpty(v.Model)) return false;
            if (v.ProductionYear > 0) return false;
            if (!string.IsNullOrEmpty(v.Country)) return false;
            if (!string.IsNullOrEmpty(v.City)) return false;
            if (!string.IsNullOrEmpty(v.Description)) return false;
            if (!string.IsNullOrEmpty(v.ImagePath)) return false;
            return true;
        }

        // Sorting, search and favorites logic
        // Author : Etienne Martel (xmartee00, 294535)

        public void ToggleFavorite(int id)
        {
            for (int i = 0; i < vehicles.Count; i++)
            {
                if (vehicles[i].Id == id)
                {
                    Vehicle current = vehicles[i];
                    Vehicle updated = new Vehicle();
                    updated.Id = current.Id;
                    updated.Brand = current.Brand;
                    updated.Model = current.Model;
                    updated.ProductionYear = current.ProductionYear;
                    updated.VehicleCountry = current.VehicleCountry;
                    updated.SpotDate = current.SpotDate;
                    updated.Country = current.Country;
                    updated.City = current.City;
                    updated.Description = current.Description;
                    updated.ImagePath = current.ImagePath;
                    updated.IsFavorite = !current.IsFavorite;
                    vehicles[i] = updated;
                    break;
                }
            }
        }

        public List<Vehicle> GetVehicles(string sortBy, string order, string searchQuery, bool favoritesOnly)
        {
            List<Vehicle> filtered = new List<Vehicle>();
            string search = "";
            if (!string.IsNullOrEmpty(searchQuery))
                search = searchQuery.Trim().ToLower();

            for (int i = 0; i < vehicles.Count; i++)
            {
                Vehicle v = vehicles[i];
                if (favoritesOnly && !v.IsFavorite)
                {
                    continue;
                }
                if (search == "" || v.Model.ToLower().Contains(search))
                {
                    filtered.Add(v);
                }
            }

            if (sortBy == "Brand")
            {
                if (order == "Descending")
                    return filtered.OrderByDescending(v => v.DisplayBrand).ToList();
                else
                    return filtered.OrderBy(v => v.DisplayBrand).ToList();
            }
            else if (sortBy == "Vehicle country")
            {
                if (order == "Descending")
                    return filtered.OrderByDescending(v => v.VehicleCountry).ToList();
                else
                    return filtered.OrderBy(v => v.VehicleCountry).ToList();
            }
            else if (sortBy == "Photo date")
            {
                if (order == "Descending")
                    return filtered.OrderByDescending(v => ParseDate(v.SpotDate)).ToList();
                else
                    return filtered.OrderBy(v => ParseDate(v.SpotDate)).ToList();
            }
            else if (sortBy == "Photo city")
            {
                if (order == "Descending")
                    return filtered.OrderByDescending(v => v.City).ToList();
                else
                    return filtered.OrderBy(v => v.City).ToList();
            }
            else if (sortBy == "Photo country")
            {
                if (order == "Descending")
                    return filtered.OrderByDescending(v => v.Country).ToList();
                else
                    return filtered.OrderBy(v => v.Country).ToList();
            }
            else
            {
                if (order == "Descending")
                    return filtered.OrderByDescending(v => v.ProductionYear).ToList();
                else
                    return filtered.OrderBy(v => v.ProductionYear).ToList();
            }
        }
        private DateTime ParseDate(string dateText)
        {
            DateTime result;
            if (DateTime.TryParseExact(dateText, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
                return result;
            return DateTime.MinValue;
        }

        public string GetCategoryForVehicle(Vehicle v, string sortBy)
        {
            if (sortBy == "Brand")
                return v.DisplayBrand;
            if (sortBy == "Vehicle country")
                return v.VehicleCountry;
            if (sortBy == "Photo date")
                return v.FormattedSpotDate;
            if (sortBy == "Photo city")
            {
                if (string.IsNullOrEmpty(v.City)) return "Unspecified city";
                return v.City;
            }
            if (sortBy == "Photo country")
            {
                if (string.IsNullOrEmpty(v.Country)) return "Unspecified country";
                return v.Country;
            }

            if (v.ProductionYear > 0)
                return v.ProductionYear.ToString();
            return "Unspecified year";
        }

        // Bin management (restore, perma delete, empty bin)
        // Author : Etienne Martel (xmartee00, 294535)

        public List<Vehicle> GetDeletedVehicles()
        {
            return deletedVehicles;
        }

        public void RestoreVehicle(int id)
        {
            for (int i = 0; i < deletedVehicles.Count; i++)
            {
                if (deletedVehicles[i].Id == id)
                {
                    vehicles.Add(deletedVehicles[i]);
                    deletedVehicles.RemoveAt(i);
                    break;
                }
            }
        }

        public void RestoreAllVehicles()
        {
            for (int i = 0; i < deletedVehicles.Count; i++)
            {
                vehicles.Add(deletedVehicles[i]);
            }
            deletedVehicles.Clear();
        }

        public void PermanentlyDeleteVehicle(int id)
        {
            for (int i = 0; i < deletedVehicles.Count; i++)
            {
                if (deletedVehicles[i].Id == id)
                {
                    deletedVehicles.RemoveAt(i);
                    break;
                }
            }
        }

        public void EmptyBin()
        {
            deletedVehicles.Clear();
        }
    }
}
