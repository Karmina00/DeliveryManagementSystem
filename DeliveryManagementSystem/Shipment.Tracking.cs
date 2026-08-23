using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryManagementSystem
{
    internal partial class Shipment
    {
        private string _trackingStatus = "In Transit";
        partial void OnTrackingStatusChanged(string newStatus);

        public string GetTrackingStatus()
        {
            return _trackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            _trackingStatus = newStatus;

            OnTrackingStatusChanged(newStatus);
        }
    }
}
