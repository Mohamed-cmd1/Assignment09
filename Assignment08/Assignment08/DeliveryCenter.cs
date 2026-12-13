using Assignment08;

namespace Assignment08
{
    public class DeliveryCenter : ITracking, IInsurable
    {
        private string centerName;
        private Shipment[] shipments;

        public decimal CalculateInsurance()
        {
            throw new NotImplementedException();
        }
        public string GetTrackStatus()
        {
            throw new NotImplementedException();
        }

        public string CenterName
        {
            get { return centerName; }
            set { centerName = value; }
        }
        public Driver Driver { get; set; }

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null &&
                        shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null ||
                string.IsNullOrWhiteSpace(shipment.TrackingCode))
            {
                return false;
            }

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }



        #region   //Create DeliveryReport7  Update DeliveryCenter

        public void PrintShipment(ITracking shipment)
            {
                Console.WriteLine(shipment.GetTrackStatus());
            }

            public void PrintInsurance(IInsurable shipment)
            {
                Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance()}");
            }


        #endregion




      #region //Reuse the existing DeliveryCenter.Add void PrintTrackingStatuses() — it loops through all shipments and prints their tracking status using the ITrackable interface.

        public void PrintTrackingStatuses()
        {
            foreach (var item in shipments)
            {
                if (item is ITracking t)
                {
                    Console.WriteLine(t.GetTrackStatus());
                }
            }
        }
        #endregion
        #region //Reuse the existing DeliveryCenter.Add void PrintTrackingStatuses() — it loops through all shipments and prints their tracking status using the ITrackable interface.

        public void PrintInsuranceCosts()
        {
            foreach (var item in shipments)
            {
                if (item is IInsurable i)
                {
                    Console.WriteLine($"Insurance Cost: {i.CalculateInsurance()}");
                }
            }
        }
        #endregion































        public System.Collections.Generic.IEnumerator<Shipment> GetEnumerator()
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                    yield return shipment;
            }
        }

       
    }
}