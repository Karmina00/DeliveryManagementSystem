using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryManagementSystem.Struct
{
    internal struct DeliveryAddress
    {
        public string city;
        public string street;
        public int buildingNumber;


        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            this.buildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{this.buildingNumber} {this.street}, {this.city}";
        }
        public override string ToString()
        {
            return $"{this.buildingNumber} {this.street}, {this.city}";
        }
    }
}
