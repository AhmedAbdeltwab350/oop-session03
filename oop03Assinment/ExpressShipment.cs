using System;
namespace oop03Assinment
{
	public class ExpressShipment: Shipment
	{
        public double ExtraFee { get; set; }

        // Constructor Chaining
        public ExpressShipment(string trackingCode, string description,
                               double weight, double deliveryFee,
                               double extraFee,
                               string street, string city, string country)
            : base(trackingCode, description, weight, deliveryFee,
                   street, city, country)
        {
            ExtraFee = extraFee;
        }

        // Override EstimatedCost
        public override double EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        // Override PrintShipment
        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Express Shipment");

            PrintBasicFields();

            Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");

            PrintEstimatedCost();
        }
    }
}

