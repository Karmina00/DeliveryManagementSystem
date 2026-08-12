using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryManagementSystem
{
    internal class Driver
    {
        public int DriverID;
        public string DriverName;
        public string PhoneNumber;


        public Driver(int driverID, string driverName, string phoneNumber)
        {
            this.DriverID = driverID;
            this.DriverName = driverName;
            this.PhoneNumber = phoneNumber;
        }

        public override string ToString()
        {
            return $"Driver ID: {DriverID}, Name: {DriverName}, Phone: {PhoneNumber}";
        }


    }
}
