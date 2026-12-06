using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{


    public class StandardShipment : Shipment
    {
        // Constructor chaining: everything is initialized by the base constructor
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
            : base(trackingCode, description, weight, deliveryFee)
        {
        }

        public StandardShipment() : base("UNKNOWN", "UNKNOWN", 1, 50)
        {
        }

        protected override string TypeName
        {
            get { return "Standard Shipment"; }
        }
    }

}
