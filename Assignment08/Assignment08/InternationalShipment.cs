using Assignment08;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment08
{
    public class InternationalShipment : Shipment, ITracking, IInsurable
    {
        public InternationalShipment(string trackingCode, string description,
       decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee)
       : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.customsFee = customsFee;
        }

        public InternationalShipment(string trackingCode, string description, decimal weight) : base(trackingCode)
        {
        }

        //Every derived class calls the base Shipment constructor with base(...) instead of repeating its initialization code. 

        private string destinationCountry;

        public string DestinationCountry
        {
            get {
                return destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        private decimal customsFee;

        public   decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value; 
                else
                    Console.WriteLine("Invalid customs fee, value not changed.");
            }
        }
        // Override the PrintShipment and EstimatedCost methods to display shipment details

        public override decimal EstimatedCost()
        {
            return DeliveryFee + ((decimal)Weight * 5m) + CustomsFee;
        }


        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code:{TrackingCode}");
            Console.WriteLine($"Description:{Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee:{DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination?.GetFullAddress() ?? "No valid address"}");
            Console.WriteLine($"Estimated Cost:{EstimatedCost()} EGP");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
            Console.WriteLine("-------------------------------------------");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Shipment {TrackingCode} to {DestinationCountry} has a customs fee of {CustomsFee} EGP.");
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost() * 0.12m;
        }
        public string GetTrackStatus()
        {

            return $"{GetType().Name} {TrackingCode} has been delivered\n";
        }
    }
}
