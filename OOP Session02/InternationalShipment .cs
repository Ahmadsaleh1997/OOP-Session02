using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    public class InternationalShipment : Shipment
    {
        private string _destinationCountry = "UNKNOWN";
        private decimal _customsFee;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            // FIX: whitespace is rejected too, not only null/empty
            set { if (!string.IsNullOrWhiteSpace(value)) _destinationCountry = value; }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set { if (value >= 0) _customsFee = value; }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        // DeliveryFee + (Weight * 5) + CustomsFee
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + CustomsFee; }
        }

        protected override string TypeName
        {
            get { return "International Shipment"; }
        }

        protected override void PrintExtraDetails()
        {
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
        }

    }
}
