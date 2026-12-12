using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    public class PriorityInternationalShipment:InternationalShipment
    {
        public sealed override void GenerateCustomsReport()
        {

        }

        public PriorityInternationalShipment( string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationcountry, decimal customsfee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationcountry, customsfee)
        {
        }
    }
}
