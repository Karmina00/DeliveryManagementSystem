using DeliveryManagementSystem.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryManagementSystem
{
    internal class InternationalShipment: Shipment
    {
        private string DestinationCountry;
        private decimal CustomsFee;

        public string destinationCountry
        {
            get { return this.DestinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    this.DestinationCountry = value;
                }
            }
        }
        public decimal customsFee
        {
            get { return this.CustomsFee; }
            set
            {
                if (value >= 0)
                {
                    this.CustomsFee = value;
                }
            }
        }
        public InternationalShipment(
             string trackingCode,
             string description,
             decimal weight,
             decimal deliveryFee,
             DeliveryAddress destination,
             string destinationCountry,
             decimal customsFee)
        : base(trackingCode, description, weight,
              deliveryFee, destination)
        {
            this.DestinationCountry = destinationCountry;
            this.CustomsFee = customsFee;
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");

        }
        public virtual string GenerateCustomsReport()
        {
            return $"Customs Report - Country: {DestinationCountry}, Customs Fee: {CustomsFee}";
        }

       
    }
}
