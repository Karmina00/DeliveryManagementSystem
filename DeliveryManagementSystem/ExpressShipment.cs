using DeliveryManagementSystem.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryManagementSystem
{
    internal class ExpressShipment : Shipment
    {
        private decimal ExtraFee;
        public decimal extraFee
        {
            get { return this.ExtraFee; }
            set
            {
                if (value >= 0)
                {
                    this.ExtraFee = value;
                }
            }
        }
    public ExpressShipment(
    string trackingCode,
    string description,
    decimal weight,
    decimal deliveryFee,
    DeliveryAddress destination,
    decimal extraFee)
    : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.extraFee = extraFee;
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + extraFee;
            }
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee}");
        }

    }
}
