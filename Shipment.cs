using System;
using System.Collections.Generic;
using System.Text;

namespace SmartDeliverySystem
{
    public struct Shipment
    {
        // -- private fields --
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;

        // -- properties --

        // TrackingCode: read-only from outside the struct
        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }

        // Description: read/write with validation
        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        // Weight: read/write with validation
        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        // DeliveryFee: public getter, private setter
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        // Destination: public read/write
        public DeliveryAddress Destination { get; set; }

        // EstimatedCost: calculated on request, not stored in a field
        public decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5); }
        }
        // -- Question 5: constructor overloading --

        // First constructor: only trackingCode, uses default values
        public Shipment(string trackingCode)
        {
            // Initialize all fields first (required for structs)
            _trackingCode = "UNKNOWN";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

            // Apply the provided code (kept as "UNKNOWN" if invalid)
            TrackingCode = trackingCode;
        }

        // Second constructor: all values
        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            // Start with valid defaults, then apply the values through validation
            _trackingCode = "UNKNOWN";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = destination;

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }
              // -- Question 6: methods --

            // Updates the fee only when newFee > 0
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
       