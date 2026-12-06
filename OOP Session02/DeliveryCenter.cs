using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    public class DeliveryCenter
    {
        
        
            private Shipment?[] shipments = new Shipment?[20];

            public string CenterName { get; set; }

            public DeliveryCenter(string centerName)
            {
                CenterName = centerName;
            }

            // Indexer by position
            public Shipment? this[int index]
            {
                get
                {
                    if (index >= 0 && index < shipments.Length)
                        return shipments[index];
                    return null;
                }
                set
                {
                    if (index >= 0 && index < shipments.Length)
                        shipments[index] = value;
                }
            }

            // Indexer by tracking code
            public Shipment? this[string trackingCode]
            {
                get
                {
                    foreach (Shipment? s in shipments)
                    {
                        if (s != null && s.TrackingCode == trackingCode)
                            return s;
                    }
                    return null;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (shipment == null)
                    return false;

                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] == null)
                    {
                        shipments[i] = shipment;
                        return true;
                    }
                }
                return false;   // center is full (20 shipments)
            }

            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i]!.TrackingCode == trackingCode)
                    {
                        shipments[i] = null;
                        return true;
                    }
                }
                return false;
            }

            // FIX: now prints every shipment in full using its own PrintShipment (polymorphism)
            public void PrintAllShipments()
            {
                bool any = false;

                foreach (Shipment? s in shipments)
                {
                    if (s != null)
                    {
                        any = true;
                        s.PrintShipment();
                        Console.WriteLine();
                        Console.WriteLine(new string('-', 40));
                        Console.WriteLine();
                    }
                }

                if (!any)
                    Console.WriteLine("No shipments stored.");
            }



        }

    }

