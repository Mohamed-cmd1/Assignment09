using Assignment08;

namespace Assignment08
{
    public class ExpressShipment : Shipment, ITracking, IInsurable
    {
        public ExpressShipment(string trackingCode, string description,
        decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
       : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee; 
        }

        private  decimal _extraFee;
        public  decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value > 0)
                    _extraFee = value;
                else
                    Console.WriteLine("Invalid extra fee, value not changed.");
            }
        }



        // Override the PrintShipment method to display shipment details

        public override decimal EstimatedCost()
        {
            return DeliveryFee + ((decimal)Weight * 5m) + ExtraFee;
        }


        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code:{TrackingCode}");
            Console.WriteLine($"Description:{Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee:{DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination?.GetFullAddress() ?? "No valid address"}");
            Console.WriteLine($"Estimated Cost:{EstimatedCost()} EGP");
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
            Console.WriteLine("-------------------------------------------");


        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost() * 0.8m;
        }
        public string GetTrackStatus()
        {

            return $"{GetType().Name} {TrackingCode} is out for delivery\n";
                   
        }
    }
}