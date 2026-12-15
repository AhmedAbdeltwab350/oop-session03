using System;
namespace oop03Assinment
{
	public class Shipment
	{
        public string TrackingCode { get; set; }
        public string Description { get; set; }
        public double Weight { get; protected set; }
        public double DeliveryFee { get; set; }

        // Composition: every shipment creates its own address.
        public DeliveryAddress DeliveryAddress { get; private set; }

        public Shipment(string trackingCode, string description,
                        double weight, double deliveryFee,
                        string street, string city, string country)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;

            DeliveryAddress = new DeliveryAddress(street, city, country);
        }

        // Virtual property
        public virtual double EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        // Method Overloading - First Version
        public void UpdateWeight(double newWeight)
        {
            Weight = newWeight;
        }

        // Method Overloading - Second Version
        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            Weight = newWeight + extraPackingWeight;
        }

        // Helper method to print common shipment information
        protected void PrintBasicFields()
        {
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Description   : " + Description);
            Console.WriteLine("Weight        : " + Weight.ToString("0.##") + " KG");
            Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
        }

        protected void PrintEstimatedCost()
        {
            Console.WriteLine("Estimated Cost: " +
                              EstimatedCost.ToString("0.##") + " EGP");
        }

        // Virtual method
        public virtual void PrintShipment()
        {
            Console.WriteLine("Shipment");

            PrintBasicFields();
            PrintEstimatedCost();
        }
    }
}

