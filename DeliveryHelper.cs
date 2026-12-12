using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    static public class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            Console.WriteLine("Printing Using DeliveryHelper...");
            shipment.PrintShipment();
            Console.WriteLine("----------------------------------");
        }
    }
}
