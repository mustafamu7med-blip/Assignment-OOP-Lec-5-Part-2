using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_Lec_5_Part_2
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string shipmentType = shipment.GetType().Name.Replace("Shipment", "");

            string trackingStatus = "Unknown";
            if (shipment is ITrackable trackable)
            {
                trackingStatus = trackable.GetTrackingStatus();
            }

            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight} KG | {trackingStatus}";

        }

        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment is ITrackable trackable)
                return trackable.GetTrackingStatus().Contains("Delivered");
            return false;
        }

    }
}
