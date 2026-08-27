using Assignment_OOP_Lec5_Part_2;

namespace Assignment_OOP_Lec_5_Part_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Shipment.GetTotalShipmentCreated();
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            DeliveryAddress address = new DeliveryAddress("Cairo", "Abbass", 123);
            Shipment standard = new StandardShipment("SH001", "Laptop", 3, 80, address);
            Console.WriteLine("Standard Shipment Creared");
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, address, 30);
            Console.WriteLine("Express Shipment Creared");
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, address, "Germany", 100);
            Console.WriteLine("International Shipment Creared");
            Console.WriteLine();
            Console.WriteLine($"Total Shipment Created : {Shipment.GetTotalShipmentCreated()}\n");
           



            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Shipment shipment2 = standard;
            Console.WriteLine($"Original Shipment : {standard.TrackingCode}");
            Console.WriteLine($"Copied Shipment : {shipment2.TrackingCode}\n");
            Console.WriteLine($"Same Object  : {object.ReferenceEquals(standard, shipment2)}\n");


            Console.WriteLine("------------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("------------------------------\n");
            standard = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Abbass", 123));
            shipment2= standard.ShallowCopy();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shipment2.Destination.City}\n");
            Console.WriteLine("Changing Copied Shipment Address...\n");
            shipment2.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shipment2.Destination.City}\n");
            Console.WriteLine($"Same DeliveryAddress Object  : {object.ReferenceEquals(standard.Destination, shipment2.Destination)}\n");


            Console.WriteLine("------------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("------------------------------\n");
            standard = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Abbass" , 123));
            shipment2= standard.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shipment2.Destination.City}\n");
            Console.WriteLine("Changing Copied Shipment Address...\n");
            shipment2.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shipment2.Destination.City}\n");
            Console.WriteLine($"Same DeliveryAddress Object  : {object.ReferenceEquals(standard.Destination, shipment2.Destination)}\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            

            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());

            Console.WriteLine();

           
            Console.WriteLine($"{standard.TrackingCode} Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"{international.TrackingCode} Is Delivered : {international.IsDelivered()}");

            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Traking Status");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            standard.UpdateTrackingStatus("Out For Delivery\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine();

            
            standard.UpdateTrackingStatus("Delivered");

            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();
        }
    }
}
