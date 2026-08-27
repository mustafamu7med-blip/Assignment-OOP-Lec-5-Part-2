using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_Lec_5_Part_2
{
    public class InternationalShipment : Shipment , ITrackable  //IInsurable
    {
        private string destinationCountry;

		public string DestinationCountry
		{
			get { return destinationCountry; }
			set { 
				if(!string.IsNullOrWhiteSpace(value))
				destinationCountry = value; }
		}
		private decimal customsFee;

		public decimal CustomsFee
		{
			get { return customsFee; }
			set { 
				if(value >= 0)
				customsFee = value; }
		}

		public InternationalShipment(string trackingCode, string description, decimal weight,
						 decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
			: base(trackingCode, description, weight, deliveryFee, destination)
        {
			DestinationCountry = destinationCountry;
			CustomsFee = customsFee;
        }

        //public override decimal EstimatedCost(decimal deliveryFee, decimal weight)
        //{
        //    return DeliveryFee + (Weight * 5) + CustomsFee;
        //}

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} Has Been Delivered.\n";
        }

        //public decimal CalculateInsurance()
        //{
        //    return EstimatedCost(DeliveryFee, Weight) * 0.12m;
        //}

        //public virtual void GeneratedCustomReport()
        //{

        //}

        //public override void PrintShipment()
   //     {
   //         Console.WriteLine("International Shipment");
   //         Console.WriteLine();
   //         Console.WriteLine($"Tracking Code       : {TrackingCode}");
   //         //Console.WriteLine($"Description         : {Description}");
   //         //Console.WriteLine($"Weight              : {Weight} KG");
   //         //Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
   //         Console.WriteLine($"Destination Country : {DestinationCountry}");
   //         //Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
   //         Console.WriteLine($"Estimated Cost      : {EstimatedCost(DeliveryFee,Weight)} EGP");
			//Console.WriteLine();
   //         Console.WriteLine("==================================");

   //     }

    }
}
