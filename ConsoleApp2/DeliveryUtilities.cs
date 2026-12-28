using System;
using System.Collections.Generic;
using System.Text;

namespace ass5
{
    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine(new string('-', 40));
        }

        public static void PrintSystemTitle()
        {
            Console.WriteLine("=== Advanced Shipment Management System ===");
            PrintSeparator();
        }
    }
}