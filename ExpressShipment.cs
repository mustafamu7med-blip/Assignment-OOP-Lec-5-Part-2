using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Assignment_OOP_Lec_5_Part_2
{
    public class ExpressShipment : Shipment , ITrackable // IInsurable
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }


            set { 
                if(value >= 0)
                
                extraFee = value; }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                         decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base (trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        //public override decimal EstimatedCost(decimal deliveryFee, decimal weight)
        //{
        //    return DeliveryFee + (Weight * 5) + ExtraFee;
        //}
        public string GetTrackingStatus()
        {
        
            return $"Shipment {TrackingCode} Is Out For Delivery.\n";
        }
    
        //public decimal CalculateInsurance()
        //{
        //    return EstimatedCost(DeliveryFee, Weight) * 0.08m;
        //}
      
        //public override  void PrintShipment()
        //{
        //    Console.WriteLine("Express Shipment");
        //    Console.WriteLine();
        //    Console.WriteLine($"Tracking Code  : {TrackingCode}");
        //    //Console.WriteLine($"Description    : {Description}");
        //    //Console.WriteLine($"Weight         : {Weight} KG");
        //    //Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
        //    Console.WriteLine($"Extra Fee      : {ExtraFee} EGP");
        //    Console.WriteLine($"Estimated Cost : {EstimatedCost(DeliveryFee,Weight)} EGP");
        //    Console.WriteLine();
        //    Console.WriteLine("---------------------------------");
        //}

    }
}
