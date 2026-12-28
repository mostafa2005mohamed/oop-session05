using System;
using System.Collections.Generic;
using System.Text;

namespace ass5
{
    using System;

    public abstract partial class shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public static int TotalShipmentsCreated;

        static shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }
        partial void OnTrackingStatusChanged(string newStatus);

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public string TrackingCode
        {
            get { return trackingCode; }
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
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public delivery Destination { get; set; }

        public  abstract decimal EstimatedCost
        {
            get;
        }

        public shipment(string trackingCode):this (trackingCode,"unknown",1,50,new delivery("Unknown","Unknown",0))
        {
            
        }

        public shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, delivery destination)
        {
            this.trackingCode = trackingCode;
            Destination = destination;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            TrackingStatus = "crated";
            TotalShipmentsCreated++;
        }
        public shipment CopyShipment()
        {
            return (shipment)this.MemberwiseClone();
        }
        public shipment ShallowCopy()
        {
            return (shipment)this.MemberwiseClone();
        }
        public shipment DeepCopy()
        {
            shipment copy = (shipment)this.MemberwiseClone();
            if (Destination != null)
            {
                copy.Destination = new delivery(Destination.City, Destination.Street, Destination.BuildingNumber);
            }
            return copy;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                deliveryFee = newFee;
        }

        public abstract void PrintShipment();
        
    }
}
