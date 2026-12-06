// Author : Mathis Hernandez (xhernam00, 295585)
// Class representing a car in our portfolio

using System;
using System.Globalization;

namespace AutoFolio.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public int ProductionYear { get; set; } = 0;
        public string VehicleCountry { get; set; } = "Unknown";
        public string SpotDate { get; set; } = "";
        public string Country { get; set; } = "";
        public string City { get; set; } = "";
        public string Description { get; set; } = "";
        public string ImagePath { get; set; }

        public string DisplayBrand
        {
            get
            {
                if (string.IsNullOrEmpty(Brand))
                    return "New vehicle";
                return Brand;
            }
        }

        public string DisplayModelAndYear
        {
            get
            {
                string result = "";
                if (!string.IsNullOrEmpty(Model))
                    result = " " + Model;
                if (ProductionYear > 0)
                    result = result + " (" + ProductionYear + ")";
                return result;
            }
        }
        public string DisplayModelAndDate
        {
            get
            {
                string result = "";
                if (!string.IsNullOrEmpty(Model))
                    result = " " + Model;
                if (!string.IsNullOrEmpty(SpotDate))
                    result = result + " (" + SpotDate + ")";
                return result;
            }
        }

        public string DisplayProductionYear
        {
            get
            {
                if (ProductionYear > 0)
                    return ProductionYear.ToString();
                return "";
            }
        }

        public string DisplaySubtitle
        {
            get
            {
                if (string.IsNullOrEmpty(City))
                    return SpotDate;
                return SpotDate + " - " + City;
            }
        }
        public string DisplayLocation
        {
            get
            {
                if (!string.IsNullOrEmpty(City) && !string.IsNullOrEmpty(Country))
                    return City + ", " + Country;
                if (!string.IsNullOrEmpty(City))
                    return City;
                if (!string.IsNullOrEmpty(Country))
                    return Country;
                return "Unspecified location";
            }
        }

        public bool HasImage
        {
            get { return !string.IsNullOrEmpty(ImagePath); }
        }

        public bool HasNoImage
        {
            get { return string.IsNullOrEmpty(ImagePath); }
        }

        public string FormattedSpotDate
        {
            get
            {
                DateTime parsed;
                if (DateTime.TryParseExact(SpotDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                {
                    return parsed.ToString("MMMM d, yyyy", CultureInfo.InvariantCulture);
                }
                return SpotDate;
            }
        }

        // Properties for the management of Favorites : Etienne Martel (xmartee00, 294535)
        public bool IsFavorite { get; set; } = false;
        public string FavoriteStar
        {
            get
            {
                if (IsFavorite)
                    return "★";
                return "☆";
            }
        }
    }
}
