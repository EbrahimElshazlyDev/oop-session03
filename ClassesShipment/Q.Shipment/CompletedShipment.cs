using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Assignmentoop3.ClassesShipment.Q.Shipment
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trakingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination) : base(trakingcode, description, weight, deliveryfee, destination)
        {

        }
    


    }
}
