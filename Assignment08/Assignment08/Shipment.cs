using System;
using Assignment08;
using System;
using System.Collections.Generic;
using System.Text;
#region Q2. Create a Shipment struct
namespace Assignment08
{
    public abstract class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        public DeliveryAddress Destination { get; set; }
        protected static int TotalShipmentsCreated; //  Static Field
        static Shipment()
        {
            Console.WriteLine("Shipment System Initialized");
            TotalShipmentsCreated = 0;
        }

        // Instance constructor (the main one): increments the counter for every new object
        

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
                else
                    Console.WriteLine("Invalid weight, value not changed.");
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
                else
                    Console.WriteLine("Invalid delivery fee, value not changed.");
            }
        }



        
        public Shipment ShallowCopy() // Shallow Copy Method
        {
            return (Shipment)this.MemberwiseClone();
        }

        public Shipment DeepCopy() // Deep Copy Method
        {
            Shipment copy = (Shipment)this.MemberwiseClone();
            copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }


#endregion

 #region //create an abstract method EstimatedCost() that returns a decimal value representing the estimated cost of the shipment.
        public abstract decimal EstimatedCost();

        public virtual void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;    // Updates the shipment weight
        }
        public virtual void UpdateWeight(decimal newWeight, decimal extraPaking = 50)
        {
            UpdateWeight(newWeight + extraPaking);
        }
        #endregion




        #region Q:2. Add constructor overloading to Shipment

        
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1m, 50m, null)
        {
        }

      
        public Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;

            if (destination == null ||
                string.IsNullOrWhiteSpace(destination.City) ||
                string.IsNullOrWhiteSpace(destination.Street) ||
                destination.BuildingNumber <= 0)
            {
                Destination = null;
            }
            else
            {
                Destination = destination;
            }

            TotalShipmentsCreated++;
        }


        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }
        #endregion





        #region Q: 3. Add the following methods to Shipment: 
        public abstract void PrintShipment();

        // creates a copy of the current shipment
        // creates a copy of the current shipment
        
   
    }

}
        #endregion