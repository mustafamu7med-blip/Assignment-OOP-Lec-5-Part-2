using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_Lec_5_Part_2
{
    public class DeliveryAddress
    {
        public string City { get; set; }
        private string Street;
        private int BuildingNumber;


        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }

        public DeliveryAddress Copy() 
        {
            return new DeliveryAddress(City , Street, BuildingNumber);
        }
    }
}
