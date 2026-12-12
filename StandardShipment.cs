using OOP_Session03;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    public class StandardShipment : Shipment
    {

        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintShipment();
        }
        public override decimal EstimatedCost => base.EstimatedCost;
    }
}
