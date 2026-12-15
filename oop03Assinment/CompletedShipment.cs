using System;
namespace oop03Assinment
{
	public class CompletedShipment : Shipment
	{
        public CompletedShipment(string trackingCode, string description,
                             double weight, double deliveryFee,
                             string street, string city, string country)
        : base(trackingCode, description, weight, deliveryFee,
               street, city, country)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Completed Shipment");

            PrintBasicFields();
            PrintEstimatedCost();
        }
    }
}

