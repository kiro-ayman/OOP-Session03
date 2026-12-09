namespace OOP_Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 1
            #region Q1
            // a)  
            //overloading : same function name in same class but change return type or prammeters same person with many tasks happen in compile tim depend on refrence 
            //overiding : you ovveride on function in other class but must be inherite from parent many people same task with diffrent behave happen in run time depend on object

            // b)
            // static:  resolved in compile time by compiler , refrence tybe decide use what
            // dynamic: resolved in run time by clr          , object decide use what 

            #endregion

            #region Q2
            //a) seald class : it stop inheritance from class so it protect it
            //b) seald method: it stops overriding on method
            //c) can't be overriden , bec seald stop overriding 
            #endregion
            #endregion


            #region part2 


            Driver driver = new Driver(123, "kiro", 01023418177);

            // b. Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();


            // c. Assign the Driver to the DeliveryCenter
            center.Driver = driver;

            // d, e, f. Create the three shipment types
            DeliveryAddress address1 =
                new DeliveryAddress("Cairo", "Nasr City", 10);

            DeliveryAddress address2 =
                new DeliveryAddress("Giza", "Faisal", 20);

            DeliveryAddress address3 =
                new DeliveryAddress("Berlin", "Main Street", 30);

            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80m, address1
            );

            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 30m, address2, 30m
            );

            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120m, address3, "Germany",100m
            );

            // g. Add all shipments to the DeliveryCenter. 
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // h. Print all shipments
            Console.WriteLine("Printing All Shipments...");
            center.PrintAllShipments();


            // i. Use DeliveryHelper
            Console.WriteLine("Printing Using DeliveryHelper...");

            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("Standard Shipment Printed Successfully.");

            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("Express Shipment Printed Successfully.");

            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("International Shipment Printed Successfully.");


            // j. Demonstrate both UpdateWeight() versions
            Console.WriteLine("Updating Weight...");

            Console.WriteLine($"Original Weight: {standard.Weight} KG ");
            standard.UpdateWeight(4);
            Console.WriteLine($"Updated Weight: {standard.Weight} KG ");
            express.UpdateWeight(2, 3);
            Console.WriteLine($"Updated Weight After Packing: {express.Weight} KG ");


            // k. Create a mixed Shipment array
            Shipment[] mixedShipments =
            {
                standard,
                express,
                international
            };

            foreach (Shipment shipment in mixedShipments)
            {
                shipment.PrintShipment();
            }


            #endregion
        }

        static string ReadNonEmptyString(string message)
        {
            Console.Write(message);
            string value = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
                Console.Write(message);
                value = Console.ReadLine();
            }
            return value;
        }

        static decimal ReadNonNegativeDecimal(string message)
        {
            Console.Write(message);
            decimal value;
            while (!decimal.TryParse(Console.ReadLine(), out value) || value < 0)
            {
                Console.WriteLine("Input must be a non-negative decimal. Please try again.");
                Console.Write(message);
            }
            return value;
        }

        static decimal ReadPositiveDecimal(string message)
        {
            decimal value;

            Console.Write(message);

            while (!decimal.TryParse(Console.ReadLine(), out value)
                   || value <= 0)
            {
                Console.Write("Invalid input. Enter a number greater than 0: ");
            }

            return value;
        }

    }
}
