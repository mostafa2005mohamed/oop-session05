using ass5;
using ass6;
using System;

namespace assignment8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            delivery address = new delivery("Cairo", "Tahrir St", 7);

            standardshipment s1 = new standardshipment("SH001", "Laptop", 2, 95, address);
            expressshipment s2 = new expressshipment("SH002", "Documents", 1, 70, address, 5);
            internationalshipment s3 = new internationalshipment("SH003", "Artwork", 5, 260, address, "germany", 0);

            DeliveryCenter center = new DeliveryCenter("DHL");
            center.AddShipment(s1);
            center.AddShipment(s2);
            center.AddShipment(s3);

            Console.WriteLine("Delivery Center");
            Console.WriteLine(new string('-', 40));
            center.PrintAllShipments();

            Console.WriteLine("\nTracking Status");
            Console.WriteLine(new string('-', 40));
            ITrackable[] trackables = new ITrackable[] { s1, s2, s3 };
            foreach (ITrackable t in trackables)
            {
                Console.WriteLine(t.GetTrachingStatus());
            }

            Console.WriteLine("\nInsurance");
            Console.WriteLine(new string('-', 40));
            IInsurable[] insurables = new IInsurable[] { s1, s2, s3 };
            Console.WriteLine($"Standard Shipment Insurance : {insurables[0].Calculateinsurance()} EGP");
            Console.WriteLine($"Express Shipment Insurance : {insurables[1].Calculateinsurance()} EGP");
            Console.WriteLine($"International Shipment Insurance : {insurables[2].Calculateinsurance()} EGP");

            Console.WriteLine("\nInterface Polymorphism Demonstrated Successfully.");
            Console.ReadLine();
        }
    }
}
