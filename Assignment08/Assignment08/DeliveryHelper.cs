using System;
using System.Collections.Generic;
using System.Text;
using Assignment08;

namespace Assignment08
{
    public class DeliveryHelper  
    {
        public virtual void PrintShipmentDetails(Shipment shipment)
        {

            shipment.PrintShipment();
        }

    }
}
