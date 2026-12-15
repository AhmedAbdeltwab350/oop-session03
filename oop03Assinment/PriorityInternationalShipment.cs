using System;
namespace oop03Assinment
{
	public class PriorityInternationalShipment : InternationalShipment
	{
        // Constructor Chaining to InternationalShipment
        public PriorityInternationalShipment(string trackingCode,
                                             string description,
                                             double weight,
                                             double deliveryFee,
                                             string destinationCountry,
                                             double customsFee,
                                             string street,
                                             string city,
                                             string country)
            : base(trackingCode, description, weight, deliveryFee,
                   destinationCountry, customsFee,
                   street, city, country)
        {
        }

        // Override PrintShipment
        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Priority International Shipment");

            PrintBasicFields();

            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Customs Fee          : " + CustomsFee + " EGP");

            PrintEstimatedCost();
        }

        // Sealed Method
        // No class inheriting from this class can override this method again.
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority customs report generated for " + TrackingCode);
        }
    }
}

