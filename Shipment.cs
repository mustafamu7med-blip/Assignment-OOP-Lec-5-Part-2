using Assignment_OOP_Lec_5_Part_2;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;

namespace Assignment_OOP_Lec_5_Part_2
{
    public partial class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }


        public Shipment(string trackingCode, string description, decimal weight,
                         decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            TotalShipmentsCreated++;
        }
        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        public decimal EstimatedCost()
        {
            return DeliveryFee + (Weight * 5);
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public decimal UpdateWeight(decimal weightUpdate)
        {
            return Weight = weightUpdate;
        }
        public decimal UpdateWeight(decimal weightUpdate, decimal extraPackingWeight)
        {
            return Weight = weightUpdate + extraPackingWeight;
        }

        public Shipment CopyShipment()
        {
            return new Shipment(TrackingCode, Description, Weight, DeliveryFee, Destination);
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            return new Shipment(TrackingCode, Description, Weight, DeliveryFee, Destination.Copy());
        }
        public static int TotalShipmentsCreated = 0;

        static Shipment()
        {
            Console.WriteLine("Shipment System Initialized");
        }

        public static int GetTotalShipmentCreated()
        {
            return TotalShipmentsCreated;
        }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking Status Changed To : {newStatus}");
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Code: {TrackingCode} | Destination: {Destination.City}");
        }
       
    


        //{
        //Console.WriteLine($"Tracking Code: {TrackingCode}");
        //Console.WriteLine($"Description: {Description}");
        //Console.WriteLine($"Weight: {Weight} KG");
        //Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        //Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        //Console.WriteLine($"Estimated Cost: {EstimatedCost(DeliveryFee,Weight)} EGP");
        //}

    }
}
