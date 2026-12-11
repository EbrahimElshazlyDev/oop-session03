using  C_Assignmentoop3.ClassesShipment.Q.Shipment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace C_Assignmentoop3.ClassesShipment.Q.Shipment
{

    internal class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public ExpressShipment(string trakingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination, decimal extraFee) :base(trakingcode, description, weight, deliveryfee, destination)
        {
            ExtraFee = extraFee;
        }

        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }

            set
            {
                extraFee = value >= 0 ? value : extraFee;

            }

        }

        public override decimal CalculateDeliveryCost()
        {
            return DeliveryFee + (Weight * 5) + ExtraFee;
        }

        public override void printShipment()
        {
            Console.WriteLine("Express Shipment");
            base.printShipment();
            Console.WriteLine($"Etra Fee : {ExtraFee}");
        }

    }
}
