using System;
using System.Collections.Generic;
using System.Text;


#region Q1. Create a DeliveryAddress    
namespace Assignment08
{
    public  class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{City}, {Street}, {BuildingNumber}";
        }
    }

    public class Customer
    {
        public string Name { get; set; } = "";
    }
    
}

    #endregion