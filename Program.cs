namespace Assignment6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region
            /* Q1.Overloading, Overriding, and Binding
             a) What is the difference between Method Overloading and Method Overriding?
            ##Doing the same Method with the same Name but differnt into Type Order Number##

             b) What is the difference between Static Binding and Dynamic Binding?
            ##Static Binding : Determine The Executed Method While Compile Time##
            ##Dynamic Binding : Determine The Executed Method While Run Time based on Object time##

             */
            #endregion

            #region
            /* Q2.Sealed Classes and Methods
              a) What is the purpose of the sealed keyword when applied to a class?
                ##Prevent any class inhert from the sealed one ##

              b) What is the difference between a sealed class and a sealed method?
                ##Sealed Class : Prevent Inheritance from the class##
                ##Sealed Method : Prevent any Child class from doing Overide to this Method##

              c) Can a sealed method be overridden? Why?
                ##No, a sealed method cannot be overridden again because the sealed keyword prevents it##

             */
            #endregion

            #region

            #endregion

            #region


            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);

            // Create Driver
            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

            center.Driver = driver;

            // Create Shipments
            StandardShipment standard = new StandardShipment(
                "SH001",
                "Laptop",
                3,
                80,
                default
            );

            ExpressShipment express = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2,
                60,
                default,
                30
            );

            InternationalShipment international = new InternationalShipment(
                "SH003",
                "Television",
                8,
                120,
                default,
                "Germany",
                100
            );

            // Add Shipments to DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // Print All Shipments
            center.PrintAllShipments();

            // Printing Using DeliveryHelper
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(international);

            // Update Weight
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");
            Console.WriteLine();

            Console.WriteLine($"Original Weight : {standard.Weight} KG");

            standard.UpdateWeight(5);

            Console.WriteLine($"Updated Weight : {standard.Weight} KG");

            standard.UpdateWeight(5, 0.5m);

            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");




            //international.PrintShipment();
            //Console.WriteLine("\n------------------------------");

            //if (center.AddShipment(standard))
            //    Console.WriteLine("Shipment Added Successfully.");

            //if (center.AddShipment(express))
            //    Console.WriteLine("Shipment Added Successfully.");

            //if (center.AddShipment(international))
            //    Console.WriteLine("Shipment Added Successfully.");

            //Console.WriteLine();

            //center.PrintAllShipments();



            //Search For Shipment
            //Console.WriteLine();

            //Console.Write("Enter Tracking Code to Search: ");
            //string searchCode = Console.ReadLine();

            //Shipment foundShipment = center[searchCode];

            //if (foundShipment != null)
            //{
            //    Console.WriteLine("Shipment Found Successfully.");
            //    Console.WriteLine();
            //    foundShipment.PrintShipment();
            //}
            //else
            //{
            //    Console.WriteLine("Shipment not found.");
            //}

            //Remove Shipment


            //Console.WriteLine();

            //Console.Write("Enter Tracking Code to Remove: ");
            //string removeCode = Console.ReadLine();

            //bool isRemoved = center.RemoveShipment(removeCode);

            //if (isRemoved)
            //{
            //    Console.WriteLine("Shipment Removed Successfully.");
            //}
            //else
            //{
            //    Console.WriteLine("Shipment not found.");
            //}

            //Print The Remaining
            //Console.WriteLine("Remaining Shipments");


            //for (int i = 0; i < 20; i++)
            //{
            //    if (center[i] == null)
            //    {
            //        break;
            //    }

            //    Console.WriteLine();
            //    Console.WriteLine($"Tracking Code : {center[i].TrackingCode}");
            //}

            #endregion


        }
    }
}
