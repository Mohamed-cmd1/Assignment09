
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace Assignment08
{
    public class StandardShipment : Shipment, ITracking, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)


        {
        }

        // Override the PrintShipment method to display shipment details

        public override decimal EstimatedCost()
        {
            return (DeliveryFee + ((decimal)Weight * 5m));
        }


        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code:{TrackingCode}");
            Console.WriteLine($"Description:{Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee:{DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination?.GetFullAddress() ?? "No valid address"}");
            Console.WriteLine($"Estimated Cost:{EstimatedCost()} EGP");
            Console.WriteLine("-------------------------------------------");
        }
        public decimal CalculateInsurance()
        {
            return  EstimatedCost() * 0.5m;
            
        }
        
        
        public string GetTrackStatus()
        {

            return $"{GetType().Name}: {TrackingCode} is ready for delivery\n";
                   
        }


    }

}
