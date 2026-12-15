using System;
namespace oop03Assinment
{
	public class StandardShipment: Shipment
	{
        // Constructor Chaining 
        public StandardShipment(string trackingCode, string description,
                                double weight, double deliveryFee,
                                string street, string city, string country)
            : base(trackingCode, description, weight, deliveryFee,
                   street, city, country)
        {
        }


        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Standard Shipment");

            PrintBasicFields();
            PrintEstimatedCost();
        }
    }
}

