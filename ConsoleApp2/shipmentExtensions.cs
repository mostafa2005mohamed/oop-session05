using System;
using System.Collections.Generic;
using System.Text;

namespace ass5
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this shipment s)
        {
            return $"{s.TrackingCode} | {s.GetType().Name} | {s.Weight} KG | {s.TrackingStatus}";
        }

        public static bool IsDelivered(this shipment s)
        {
            return s.TrackingStatus == "Delivered";
        }
    }
}