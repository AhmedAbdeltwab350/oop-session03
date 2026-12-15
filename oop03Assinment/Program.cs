namespace oop03Assinment;

class Program
{
    static void Main(string[] args)
    {
        // a. Create a Driver

        Driver driver = new Driver(
            "D001",
            "Ahmed Mohamed",
            "01000000000"
        );


        // b. Create a DeliveryCenter

        DeliveryCenter center = new DeliveryCenter(10);

        // c. Assign Driver to DeliveryCenter
        center.Driver = driver;


        // d. Create StandardShipment

        StandardShipment standard = new StandardShipment(
            "SH001",
            "Laptop",
            3,
            80,
            "Main Street",
            "Cairo",
            "Egypt"
        );

        // e. Create ExpressShipment

        ExpressShipment express = new ExpressShipment(
            "SH002",
            "Mobile Phone",
            2,
            60,
            30,
            "Tahrir Street",
            "Cairo",
            "Egypt"
        );

        // f. Create InternationalShipment

        InternationalShipment international = new InternationalShipment(
            "SH003",
            "Television",
            8,
            120,
            "Germany",
            100,
            "Airport Street",
            "Cairo",
            "Egypt"
        );


        // g. Add All Shipments

        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        // h. Print All Shipments

        center.PrintAllShipments();


        // i. Use DeliveryHelper

        Console.WriteLine();
        Console.WriteLine("Printing Using DeliveryHelper...");
        Console.WriteLine();

        DeliveryHelper.PrintShipmentDetails(standard);

        DeliveryHelper.PrintShipmentDetails(express);

        DeliveryHelper.PrintShipmentDetails(international);


        Console.WriteLine();
        Console.WriteLine("==========================================");
        Console.WriteLine("Updating Weight...");

        Console.WriteLine("Original Weight : " + standard.Weight + " KG");

        // First UpdateWeight()
        standard.UpdateWeight(5);

        Console.WriteLine("Updated Weight : " + standard.Weight + " KG");

        // Second UpdateWeight()
        standard.UpdateWeight(5, 0.5);

        Console.WriteLine("Updated Weight After Packing : " +
                          standard.Weight + " KG");

        // k. Create Shipment[] with Mixed Types

        Console.WriteLine();
        Console.WriteLine("==========================================");
        Console.WriteLine("Printing Using Shipment[]...");
        Console.WriteLine();

        Shipment[] allShipments =
        {
            standard,
            express,
            international
        };

        foreach (Shipment shipment in allShipments)
        {
            // Dynamic Binding
            shipment.PrintShipment();
            Console.WriteLine();
        }

        // l. Demonstrate Sealed Class

        CompletedShipment completed = new CompletedShipment(
            "SH004",
            "Documents",
            1,
            50,
            "Nasr City",
            "Cairo",
            "Egypt"
        );

        Console.WriteLine("Sealed class demonstration:");
        completed.PrintShipment();

        // Demonstrate Sealed Method

        PriorityInternationalShipment priority =
            new PriorityInternationalShipment(
                "SH005",
                "Important Documents",
                2,
                100,
                "France",
                50,
                "Haram Street",
                "Giza",
                "Egypt"
            );

        Console.WriteLine();
        Console.WriteLine("Sealed method demonstration:");

        priority.GenerateCustomsReport();

        Console.ReadLine();
    }
}


