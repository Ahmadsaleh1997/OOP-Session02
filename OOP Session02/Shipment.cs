using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    public class Shipment
    {

        private string _trackingCode = "UNKNOWN";
        private string _description = "UNKNOWN";
        private decimal _weight = 1;
        private decimal _deliveryFee = 50;
        private DeliveryAddress _destination = new DeliveryAddress("UNKNOWN", "UNKNOWN", 0);

        public string TrackingCode
        {
            get { return _trackingCode; }
            private set { if (!string.IsNullOrWhiteSpace(value)) _trackingCode = value; }
        }

        public string Description
        {
            get { return _description; }
            set { if (!string.IsNullOrWhiteSpace(value)) _description = value; }
        }

        public decimal Weight
        {
            get { return _weight; }
            set { if (value > 0) _weight = value; }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set { if (value >= 0) _deliveryFee = value; }
        }

        public DeliveryAddress Destination
        {
            get { return _destination; }
            set { _destination = value; }
        }

        // Constructor overloading
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("UNKNOWN", "UNKNOWN", 0);
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = new DeliveryAddress("UNKNOWN", "UNKNOWN", 0);
        }

        // Renamed from updateDeliveryFee to match the assignment (UpdateDeliveryFee)
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee >= 0)
            {
                DeliveryFee = newFee;
            }
        }

        // FIX: was DeliveryFee * (Weight + 5). Formula is DeliveryFee + (Weight * 5)
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // Title printed at the top of each shipment (overridden by the child classes)
        protected virtual string TypeName
        {
            get { return "Shipment"; }
        }

        // Child classes print their own extra fields here
        protected virtual void PrintExtraDetails()
        {
        }

        // FIX: now virtual-friendly, uses the EGP format and prints the Estimated Cost
        public virtual void PrintShipment()
        {
            Console.WriteLine(TypeName);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            PrintExtraDetails();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

    }
}
