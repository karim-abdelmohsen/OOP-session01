using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliverySystem
{
   public struct DeliveryCenter
    {
        private Shipment[] _shipments;

        // Parameterless constructor so the array is always created
        public DeliveryCenter()
        {
            _shipments = new Shipment[10];
        }

        // Integer indexer
        public Shipment this[int index]
        {
            get
            {
                if (_shipments != null && index >= 0 && index < _shipments.Length)
                    return _shipments[index];
                return default;
            }
            set
            {
                if (_shipments != null && index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        // String indexer (search by tracking code)
        public Shipment this[string trackingCode]
        {
            get
            {
                if (_shipments != null)
                {
                    for (int i = 0; i < _shipments.Length; i++)
                    {
                        if (_shipments[i].TrackingCode != null && _shipments[i].TrackingCode == trackingCode)
                            return _shipments[i];
                    }
                }
                return default;
            }
        }

        // Adds the shipment to the first available position
        public bool AddShipment(Shipment shipment)
        {
            if (_shipments == null)
                _shipments = new Shipment[10];

            for (int i = 0; i < _shipments.Length; i++)
            {
                // An empty slot is a default Shipment (TrackingCode == null)
                if (_shipments[i].TrackingCode == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false; // delivery center is full
        }
    }
}
