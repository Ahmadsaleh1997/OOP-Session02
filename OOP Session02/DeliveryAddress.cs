using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string street, string city, int buildingNumber)
        {
            Street = street;
            City = city;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{Street}, {City}, {BuildingNumber}";
        }

        // So printing an address shows its data instead of "OOP_Session02.DeliveryAddress"
        public override string ToString()
        {
            return GetFullAddress();
        }

    }         
        
    }
