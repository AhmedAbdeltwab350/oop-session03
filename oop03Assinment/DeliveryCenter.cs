using System;
namespace oop03Assinment
{
	public class DeliveryCenter
	{
        private Shipment[] shipments;
        private int shipmentCount;

        // Aggregation: Driver exists independently.
        public Driver Driver { get; set; }

        public DeliveryCenter(int capacity)
        {
            shipments = new Shipment[capacity];
            shipmentCount = 0;
        }

        // AddShipment Method
        public void AddShipment(Shipment shipment)
        {
            if (shipmentCount < shipments.Length)
            {
                shipments[shipmentCount] = shipment;
                shipmentCount++;

                Console.WriteLine("Shipment added successfully.");
            }
            else
            {
                Console.WriteLine("Delivery Center is full.");
            }
        }

        // RemoveShipment Method
        public void RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipmentCount; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    // Move the remaining shipments one position left.
                    for (int j = i; j < shipmentCount - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipmentCount--;
                    shipments[shipmentCount] = null;

                    Console.WriteLine("Shipment removed successfully.");
                    return;
                }
            }

            Console.WriteLine("Shipment not found.");
        }

        // First Indexer: Access shipment using its index.
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= shipmentCount)
                {
                    throw new IndexOutOfRangeException();
                }

                return shipments[index];
            }

            set
            {
                if (index < 0 || index >= shipmentCount)
                {
                    throw new IndexOutOfRangeException();
                }

                shipments[index] = value;
            }
        }

        // Second Indexer: Access shipment using TrackingCode.
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipmentCount; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                throw new Exception("Shipment not found.");
            }

            set
            {
                for (int i = 0; i < shipmentCount; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        shipments[i] = value;
                        return;
                    }
                }

                throw new Exception("Shipment not found.");
            }
        }

        // PrintAllShipments Method
        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            if (Driver != null)
            {
                Console.WriteLine("Driver : " + Driver.FullName);
            }

            Console.WriteLine();

            // Dynamic Binding
            // Each shipment calls its own overridden PrintShipment().
            for (int i = 0; i < shipmentCount; i++)
            {
                shipments[i].PrintShipment();
                Console.WriteLine();
            }

            Console.WriteLine("==========================================");
        }
    }
}

