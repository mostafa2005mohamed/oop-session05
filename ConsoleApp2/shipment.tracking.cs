using System;
using System.Collections.Generic;
using System.Text;

namespace ass5;


    public abstract partial class shipment
    {
        public string TrackingStatus { get; private set; }

        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus)) return;
            TrackingStatus = newStatus;
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    

    partial void OnTrackingStatusChanged(string newStatus)
    {
        Console.WriteLine($"Tracking status changed to: {newStatus}");
    }
}



