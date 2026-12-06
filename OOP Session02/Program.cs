namespace OOP_Session02
{
    internal class Program
    {
        static void Main(string[] args)
        {


            /*
             * part 1:
             
             Question 1
              
             a) What is the difference between a class and a struct?

            Ans:  A class is a reference type (stored on the heap, and copying it copies the reference). 
                  A struct is a value type (copying it copies the data). Classes support inheritance, 
                  structs do not.

            b) Why are classes more suitable than structs for large applications?

            Ans:  Classes support inheritance and polymorphism, 
                  are passed by reference (no copying of big data), 
                  and let different parts of the program share and update the same object.

            Question 2

            a) Which class is the parent class? 
            Shipment

            b) Which class is the child class? 
            ExpressShipment

            c) What members are inherited by ExpressShipment? 
            TrackingCode (from Shipment). ExtraFee belongs to ExpressShipment itself.

            d) Why is inheritance better than duplicating the same code in multiple classes?

              The code is written once and reused, so it is easier to maintain: a change in the parent applies to all children.

             */

            Console.WriteLine("Enter Delivery Center Name:");
            DeliveryCenter dc1 = new DeliveryCenter(Console.ReadLine()!);

            
            Console.WriteLine();
            Console.WriteLine("--- Standard Shipment ---");
            Console.Write("Tracking Code: ");
            string code1 = Console.ReadLine()!;
            Console.Write("Description: ");
            string desc1 = Console.ReadLine()!;
            Console.Write("Weight (KG): ");
            decimal.TryParse(Console.ReadLine(), out decimal weight1);
            Console.Write("Delivery Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal fee1);

            StandardShipment standard1 = new StandardShipment(code1, desc1, weight1, fee1);

            Console.Write("Street: ");
            string street1 = Console.ReadLine()!;
            Console.Write("City: ");
            string city1 = Console.ReadLine()!;
            Console.Write("Building Number: ");
            int.TryParse(Console.ReadLine(), out int building1);
            standard1.Destination = new DeliveryAddress(street1, city1, building1);

            
            Console.WriteLine();
            Console.WriteLine("--- Express Shipment ---");
            Console.Write("Tracking Code: ");
            string code2 = Console.ReadLine()!;
            Console.Write("Description: ");
            string desc2 = Console.ReadLine()!;
            Console.Write("Weight (KG): ");
            decimal.TryParse(Console.ReadLine(), out decimal weight2);
            Console.Write("Delivery Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal fee2);
            Console.Write("Extra Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal extra2);

            ExpressShipment express1 = new ExpressShipment(code2, desc2, weight2, fee2, extra2);

            Console.Write("Street: ");
            string street2 = Console.ReadLine()!;
            Console.Write("City: ");
            string city2 = Console.ReadLine()!;
            Console.Write("Building Number: ");
            int.TryParse(Console.ReadLine(), out int building2);
            express1.Destination = new DeliveryAddress(street2, city2, building2);

            
            Console.WriteLine();
            Console.WriteLine("--- International Shipment ---");
            Console.Write("Tracking Code: ");
            string code3 = Console.ReadLine()!;
            Console.Write("Description: ");
            string desc3 = Console.ReadLine()!;
            Console.Write("Weight (KG): ");
            decimal.TryParse(Console.ReadLine(), out decimal weight3);
            Console.Write("Delivery Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal fee3);
            Console.Write("Destination Country: ");
            string country3 = Console.ReadLine()!;
            Console.Write("Customs Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal customs3);

            InternationalShipment international1 = new InternationalShipment(code3, desc3, weight3, fee3, country3, customs3);

            Console.Write("Street: ");
            string street3 = Console.ReadLine()!;
            Console.Write("City: ");
            string city3 = Console.ReadLine()!;
            Console.Write("Building Number: ");
            int.TryParse(Console.ReadLine(), out int building3);
            international1.Destination = new DeliveryAddress(street3, city3, building3);

            
            Console.WriteLine();
            Shipment[] all = { standard1, express1, international1 };
            foreach (Shipment s in all)
            {
                if (dc1.AddShipment(s))
                    Console.WriteLine("Shipment Added Successfully.");
                else
                    Console.WriteLine("Could not add shipment (center is full).");
            }

            
            string bar = new string('=', 40);
            Console.WriteLine();
            Console.WriteLine(bar);
            Console.WriteLine($"Delivery Center : {dc1.CenterName}");
            Console.WriteLine(bar);
            Console.WriteLine();
            dc1.PrintAllShipments();

            
            Console.WriteLine("Enter Tracking Code to Search:");
            string searchCode = Console.ReadLine()!;
            Shipment? found = dc1[searchCode];
            Console.WriteLine();
            if (found != null)
            {
                Console.WriteLine("Shipment found:");
                Console.WriteLine();
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            
            Console.WriteLine();
            Console.WriteLine("Enter Tracking Code to Remove:");
            string removeCode = Console.ReadLine()!;
            Console.WriteLine();
            if (dc1.RemoveShipment(removeCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment not found.");

            
            Console.WriteLine();
            Console.WriteLine(bar);
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine(bar);
            Console.WriteLine();
            dc1.PrintAllShipments();

        }
    }
}
