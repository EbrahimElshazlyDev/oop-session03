using  C_Assignmentoop3.ClassesShipment.Q.Shipment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  C_Assignmentoop3.ClassesShipment.Q.Shipment
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trakingcode,string description, decimal weight, decimal deliveryfee,DeliveryAddress destination):base(trakingcode, description, weight, deliveryfee,destination)
        {
        
        }

        public override void printShipment()
        {
            Console.WriteLine("Standard shipment");
            base.printShipment();
        }

    }
}

