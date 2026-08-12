using DeliveryManagementSystem.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryManagementSystem
{
    internal class Shipment
    {
        private string _TrackingCode;
        private string _Description;
        private decimal _Weight;
        private decimal _DeliveryFee;
        private DeliveryAddress _Destination;

        public Shipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this._TrackingCode = trackingCode;
            this._Description = description;
            this._Weight = weight;
            this._DeliveryFee = deliveryFee;
            this._Destination = destination;
        }

        public string TrackingCode
        {
            get
            {
                return this._TrackingCode;
            }
            set
            {
                if (value != null && value != " " && value != "")
                {
                    this._TrackingCode = value;
                }
            }
        }
        public string Description
        {
            get { return this._Description; }
            set
            {
                if (value != null && value != " " && value != "")
                {
                    this._Description = value;
                }
            }

        }
        public decimal Weight
        {
            get
            {
                return this._Weight;
            }
            set
            {
                if (value > 0)
                {
                    this._Weight = value;
                }
            }

        }
        public decimal DeliveryFee
        {
            get
            {
                return this._DeliveryFee;
            }
            private set
            {
                if (value > 0)
                {
                    this._DeliveryFee = value;
                }
            }
        }
        public DeliveryAddress Destination
        {
            get { return this._Destination; }
            set { this._Destination = value; }
        }

        public virtual decimal EstimatedCost
        {
            get
            {
                return _DeliveryFee + (decimal)(_Weight * 5);
            }
        }
        public Shipment(string trackingCode) : this(trackingCode, "Unknown", 1, 50m, new DeliveryAddress("Giza", "ElGiza Street", 12))
        {


        }

        public decimal UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                this._DeliveryFee = newFee;
            }
            return this._DeliveryFee;

        }
        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {this.TrackingCode}");
            Console.WriteLine($"Description: {this.Description}");
            Console.WriteLine($"Weight: {this.Weight}");
            Console.WriteLine($"Delivery Fee: {this.DeliveryFee}");
            Console.WriteLine($"Destination: {this.Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {this.EstimatedCost}\n");
            Console.WriteLine("Shipmentaddedsuccessfully \n");
        }

        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                this.Weight = newWeight;
            }

        }
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
            {
                this.Weight = newWeight + extraPackingWeight;
            }


        }
    }
}
