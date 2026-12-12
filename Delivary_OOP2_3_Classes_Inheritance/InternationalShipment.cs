using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Delivary_OOP2_Classes_Inheritance
{
    public class InternationalShipment : Shipment
    {
        private string _DestinationCountry = string.Empty;
        private decimal _CustomsFee;

        public string DestinationCountry
        {
            get { return _DestinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _DestinationCountry = value;
                }
            }
        }

        public decimal CustomsFee
        {
            get { return _CustomsFee; }
            set
            {
                if (value >= 0)
                {
                    _CustomsFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} kg");
            Console.WriteLine($"Delivery Fee: ${DeliveryFee}");
            Console.WriteLine($"Estimated Cost: ${EstimatedCost}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: ${CustomsFee}");
        }
        public virtual string GenerateCustomsReport()
        {
            return $"Customs Report for Shipment {TrackingCode}:\n" +
                   $"Destination Country: {DestinationCountry}\n" +
                   $"Customs Fee: ${CustomsFee}\n" +
                   $"Estimated Cost: ${EstimatedCost}";
        }
    }
}