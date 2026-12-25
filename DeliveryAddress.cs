using System;
using System.Collections.Generic;
using System.Text;

namespace Ass_Opp_02
{

    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = string.IsNullOrWhiteSpace(city) ? "Unknown" : city.Trim();
            Street = string.IsNullOrWhiteSpace(street) ? "Unknown" : street.Trim();
            BuildingNumber = buildingNumber > 0 ? buildingNumber : 1;
        }

        public string GetFullAddress() => $"{BuildingNumber} {Street}, {City}";
    }
}
