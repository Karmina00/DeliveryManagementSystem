using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryManagementSystem
{
    internal class DeliveryCenter
    {
        public Driver Driver { get; set; }
        private Shipment?[] _Shipments;

        public string CenterName { get; set; }

        public DeliveryCenter(string centerName , Driver driver)
        {
            this.CenterName = centerName;
            this.Driver = driver;
            _Shipments = new Shipment?[20];
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < _Shipments.Length)
                {
                    return _Shipments[index];
                }

                return null;
            }

            set
            {
                if (index >= 0 && index < _Shipments.Length)
                {
                    _Shipments[index] = value;
                }
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _Shipments.Length; i++)
                {
                    if (_Shipments[i] != null &&
                        _Shipments[i].TrackingCode == trackingCode)
                    {
                        return _Shipments[i];
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _Shipments.Length; i++)
            {
                if (_Shipments[i] == null)
                {
                    _Shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _Shipments.Length; i++)
            {
                if (_Shipments[i] != null &&
                    _Shipments[i].TrackingCode == trackingCode)
                {
                    _Shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < _Shipments.Length; i++)
            {
                if (_Shipments[i] != null)
                {
                    _Shipments[i].PrintShipment();
                }
            }
        }
    }
}
