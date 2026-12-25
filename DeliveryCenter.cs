using System;
using System.Collections.Generic;
using System.Text;

namespace Ass_Opp_02
{
    public class DeliveryCenter
    {
        private readonly Shipment[] _shipments = new Shipment[20];

        public string CenterName { get; set; } = "Default Center";

        public Shipment? this[int index]
        {
            get => (index >= 0 && index < _shipments.Length) ? _shipments[index] : null;
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value!;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                foreach (var shipment in _shipments)
                {
                    if (shipment != null &&
                        shipment.TrackingCode.Equals(trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                        return shipment;
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null) return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null &&
                    _shipments[i].TrackingCode.Equals(trackingCode.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    _shipments[i] = null!;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center: {CenterName}");
            Console.WriteLine("==========================================");

            bool any = false;
            foreach (var shipment in _shipments)
            {
                if (shipment != null)
                {
                    any = true;
                    shipment.PrintShipment();
                    Console.WriteLine("------------------------------------------");
                }
            }

            if (!any)
                Console.WriteLine("No shipments in center.");
        }
    }
}
