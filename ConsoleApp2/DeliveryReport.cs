using System;
using System.Collections.Generic;
using System.Text;

namespace assignment8;

public class DeliveryReport
{
    
        public void PrintShipment(ITrackable shipment)
        {
        if (shipment == null) return;
            Console.WriteLine(shipment.GetTrachingStatus());
        }

        public void PrintShipment(IInsurable shipment)
        {
        if (shipment == null) return;

        Console.WriteLine($"Insurance: {shipment.Calculateinsurance()}");
        }
    }

