using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    internal class ExpressShipment : Shipment
    {

        private decimal _extraFee;

        // FIX: renamed ExpressFee -> ExtraFee (name required by the assignment)
        public decimal ExtraFee
        {
            get { return _extraFee; }
            set { if (value >= 0) _extraFee = value; }
        }

        // FIX: the old constructor received expressFee but never stored it
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee)
        {
            ExtraFee = extraFee;
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
            : this(trackingCode, description, weight, deliveryFee, 0)
        {
        }

        // FIX: was DeliveryFee + ExpressFee. Formula is DeliveryFee + (Weight * 5) + ExtraFee
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }

        protected override string TypeName
        {
            get { return "Express Shipment"; }
        }

        protected override void PrintExtraDetails()
        {
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
        }

    }
}
