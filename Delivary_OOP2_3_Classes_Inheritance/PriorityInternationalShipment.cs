using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Delivary_OOP2_Classes_Inheritance;

namespace Delivary_OOP2_3_Classes_Inheritance
{
    public sealed class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination,destinationCountry,customsFee)
        {   
        }
        public sealed override string GenerateCustomsReport()
        {
            return $"[PRIORITY CUSTOMS REPORT] {base.GenerateCustomsReport()} | Priority Clearance Enabled";
        }
    }
}