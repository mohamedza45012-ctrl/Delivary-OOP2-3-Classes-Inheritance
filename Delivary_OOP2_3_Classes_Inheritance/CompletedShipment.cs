using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Delivary_OOP2_Classes_Inheritance;

namespace Delivary_OOP2_3_Classes_Inheritance
{
    public sealed class CompletedShipment : Shipment 
    {
      public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
      : base(trackingCode, description, weight, deliveryFee, destination)
        {    
        }    
    }
}