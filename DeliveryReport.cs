using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_Lec_5_Part_2
{
    internal class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            if (shipment != null)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment != null)
            {
                string shipmentTypeName = shipment.GetType().Name;

                if (shipmentTypeName.EndsWith("Shipment"))
                {
                    string prefix = shipmentTypeName.Replace("Shipment", "");
                    shipmentTypeName = $"{prefix} Shipment";
                }

                Console.WriteLine($"{shipmentTypeName} Insurance : {shipment.CalculateInsurance():F2} EGP\n");
            }
        }
    }
}
