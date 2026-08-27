using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_Lec_5_Part_2
{
    public partial class Shipment : ITrackable
    {

        
        public string TrackingStatus { get; set; } = "In Transit";
        partial void OnTrackingStatusChanged(string newStatus);

        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;

            OnTrackingStatusChanged(newStatus);
        }

        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }

    }
}
