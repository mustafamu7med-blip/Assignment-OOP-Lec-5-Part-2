using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_Lec_5_Part_2
{
    public class DeliveryCenter
    {
        public string CenterName { get; set; }

        private Shipment[] shipments = new Shipment[20];

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }


        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                    return null;

                return shipments[index];
            }
            set
            {
                if (index < 0 || index >= shipments.Length)
                    return;

                shipments[index] = value;
            }
        }


        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;

                    return true;
                }
            }
            return false;
        }


        //public void PrintAllStoredShipments()
        //{
        //    for (int i = 0; i < shipments.Length; i++)   
        //    {
        //        if (shipments[i] != null)
        //        {
        //            shipments[i].PrintShipment();
        //            Console.WriteLine();
        //        }
        //    }
        //}

        public void PrintTrackingStatuses() 
        {

            foreach (ITrackable t in shipments.OfType<ITrackable>()) 
            {
                Console.WriteLine(t.GetTrackingStatus());
            }
        }
        public void PrintInsuranceCost() 
        {

            foreach (IInsurable i in shipments.OfType<IInsurable>()) 
            {
                Console.WriteLine(i.CalculateInsurance());
            }
        }
    }
}


        //public bool RemoveShipment(string trackingCode)
        //{
        //    for (int i = 0; i < shipments.Length; i++)
        //    {
        //        if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
        //        {
        //            shipments[i] = null;

        //            return true;
        //        }
        //    }
        //    return false;
        //}
