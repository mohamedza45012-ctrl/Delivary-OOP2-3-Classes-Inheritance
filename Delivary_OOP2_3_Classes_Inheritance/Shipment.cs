using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Delivary_OOP2_Classes_Inheritance
{
    public class Shipment
    {
        private string _TrackingCode = string.Empty;
        private string _Description = string.Empty;
        private decimal _Weight; 
        private decimal _DeliveryFee;    
        public DeliveryAddress Destination{ get; private set; }

        public string TrackingCode
        {
            get { return _TrackingCode; }
            private set
            {
              if(string.IsNullOrWhiteSpace(value))
              {
                // Invalid value. Keep the last valid value.
              }
              else
              {
                _TrackingCode = value;
              }
            }
        }
        public string Description
        {
            get{return _Description;}
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    // Invalid value. Keep the last valid value.
                }
                else
                {
                    _Description = value;
                }
            }
        }
        public decimal Weight
        {
            get { return _Weight; }
            set
            {
                if (value <= 0)
                {
                    // Invalid value. Keep the last valid value.
                }
                else
                {
                    _Weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get { return _DeliveryFee; }
            private set
            {
                if (value <= 0)
                {
                    // Invalid value. Keep the last valid value.
                }
                else
                {
                    _DeliveryFee = value;
                }
            }
        }
        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }
        public Shipment(string trackingCode)
        {
            if(string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentException("Tracking code cannot be null or empty.");
            } 
            TrackingCode = trackingCode;
            Description = "unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("unknown", "unknown", 0);
        }
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            if(string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentException("Tracking code cannot be null or empty.");
            }
            if(string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Description cannot be null or empty.");
            }
            if (weight <= 0)
            {
                throw new ArgumentException("Weight must be a positive value.");
            }
            
            if (deliveryFee <= 0)
            {
                throw new ArgumentException("Delivery fee must be a positive value.");
            }
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
     }   
        public void UpdateDeliveryFee(decimal newFee)
        {
            if(newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }
        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} kg");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }
        public void UpdateWeight(decimal newWeight)
        {
            if(newWeight > 0)
            {
                Weight = newWeight;
            }
        }
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight )
        {
            if(newWeight > 0 && extraPackingWeight >= 0)
            {
                Weight = newWeight + extraPackingWeight;
            }
        }
    }
}