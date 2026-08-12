using DeliveryManagementSystem.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryManagementSystem
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, 
                  description, weight,
                  deliveryFee, destination, 
                  destinationCountry, customsFee)
        {
        }
        public sealed override string GenerateCustomsReport()
        {
            return base.GenerateCustomsReport();
        }
      
    }
}
