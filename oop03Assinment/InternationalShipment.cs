using System;
namespace oop03Assinment
{
	public class InternationalShipment : Shipment
	{
        public string DestinationCountry { get; set; }
        public double CustomsFee { get; set; }

        // Constructor Chaining
        public InternationalShipment(string trackingCode,
                                     string description,
                                     double weight,
                                     double deliveryFee,
                                     string destinationCountry,
                                     double customsFee,
                                     string street,
                                     string city,
                                     string country)
            : base(trackingCode, description, weight, deliveryFee,
                   street, city, country)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        // Override EstimatedCost
        public override double EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        // Override PrintShipment
        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("International Shipment");

            PrintBasicFields();

            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Customs Fee          : " + CustomsFee + " EGP");

            PrintEstimatedCost();
        }

        // Virtual method for the sealed method requirement
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs report generated for " + TrackingCode);
        }
    }
}

