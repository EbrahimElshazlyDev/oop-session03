using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Assignmentoop3.ClassesShipment.Q.Shipment
{
    internal class PriortyinternationalShipment : InternationalShipment
    {
        public PriortyinternationalShipment(string trakingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination, string destinationcountry, decimal cF) : base(trakingcode, description, weight, deliveryfee, destination, destinationcountry, cF)
        {
        }
        public sealed override void GenerateCustomerReport()
        {
            Console.WriteLine("PriortyInternationalShipment customer Report");
        }
    }
}
