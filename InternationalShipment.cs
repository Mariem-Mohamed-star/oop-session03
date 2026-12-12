using OOP_Session03;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    public class InternationalShipment : Shipment
    {
        private string destinationcountry;

        public string DestinationCountry
        {
            get { return destinationcountry; }
            set { destinationcountry = !string.IsNullOrWhiteSpace(value) ? value : destinationcountry; }
        }
        private decimal customsfee;

        public decimal CustomsFee
        {
            get { return customsfee; }
            set { customsfee = value >= 0 ? value : customsfee; }
        }


        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationcountry, decimal customsfee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.DestinationCountry = destinationcountry;
            this.CustomsFee = customsfee;

        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs fee: {CustomsFee}");
        }

        public virtual void GenerateCustomsReport()
        {

        }
    }
}
