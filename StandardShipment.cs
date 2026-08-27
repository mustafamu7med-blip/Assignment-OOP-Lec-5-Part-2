using Assignment_OOP_Lec_5_Part_2;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_Lec5_Part_2
{
    public class StandardShipment : Shipment , ITrackable // IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight,
                         decimal deliveryFee, DeliveryAddress destination) :base (trackingCode , description, weight, deliveryFee , destination)
        {
            
        }

        //public decimal CalculateInsurance()
        //{
        //    return EstimatedCost(DeliveryFee,Weight) * 0.05m;
            
        //}

        //public override decimal EstimatedCost(decimal deliveryFee, decimal weight)
        //{
            
        //    return  DeliveryFee + (Weight * 5);

        //}

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} Is Ready\n";
        }

        //public override void PrintShipment()
        //{
        //    Console.WriteLine("Standard Shipment");
        //    Console.WriteLine();
        //    Console.WriteLine($"Tracking Code  : {TrackingCode}");
        //    Console.WriteLine($"Description    : {Description}");
        //    //Console.WriteLine($"Weight         : {Weight} KG");
        //    //Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
        //    Console.WriteLine($"Estimated Cost : {EstimatedCost(DeliveryFee,Weight)} EGP");
        //    Console.WriteLine();
        //    Console.WriteLine("---------------------------------");

        //}

       
    }
}