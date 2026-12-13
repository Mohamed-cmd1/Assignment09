
using Assignment08;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment08
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight) : base(trackingCode, description, weight)
        {
        }
        public sealed override void GenerateCustomsReport()
        {
            Console.Write("PRIORITY - ");
           
        }

    }
}


