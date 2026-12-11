using C_Assignmentoop3.ClassesShipment.Q.Shipment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  C_Assignmentoop3.ClassesShipment.Q.Shipment
{
    internal class InternationalShipment : Shipment
    {
        #region Fields
        private string destinationCountry;
        private decimal customsFee; 
        #endregion

        #region ctor
        public InternationalShipment(string trakingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination, string destinationcountry, decimal cF) : base(trakingcode, description, weight, deliveryfee, destination)
        {

            DestinationCountry = destinationcountry;
            CustomsFee = cF;



        } 
        #endregion

        #region prop
        public string DestinationCountry

        {
            get
            {
                return destinationCountry;
            }

            set
            {

                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }

        }
        public decimal CustomsFee

        {
            get
            {
                return customsFee;
            }
            set
            {
                customsFee = value >=0 ? value : customsFee;
            }

        }
        #endregion

        #region Method
        public override decimal CalculateDeliveryCost()
        {
            return DeliveryFee + (Weight * 5) + CustomsFee;
        } 

        public virtual void GenerateCustomerReport()
        {
            Console.WriteLine("InternationalShipment customer Report");
        }

        public override void printShipment()
        
        {
            Console.WriteLine("International Shipment");
            base.printShipment();
            Console.WriteLine($"Destination Country :{DestinationCountry}");
            Console.WriteLine($"Customs Fee :{CustomsFee}");
        }
        #endregion
    }
}
