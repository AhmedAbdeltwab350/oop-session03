using System;
namespace oop03Assinment
{
	public static class DeliveryHelper
	{
        public static void PrintShipmentDetails(Shipment shipment)
        {
            // Dynamic Binding
            shipment.PrintShipment();
        }
    }
}

