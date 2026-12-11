using C_Assignmentoop3.ClassesShipment.Q.Shipment;
using System;

namespace C_Assignmentoop3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Create Driver

            Console.WriteLine("Enter Driver ID:");
            int driverId = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Driver Name:");
            string driverName = Console.ReadLine();

            Console.WriteLine("Enter Driver Phone:");
            string driverPhone = Console.ReadLine();

            Driver driver = new Driver
            {
                DriverID = driverId,
                FullName = driverName,
                PhoneNumber = driverPhone
            };


            // 2. Create DeliveryCenter

            DeliveryCenter center = new DeliveryCenter(10);

            center.Driver = driver;


            // 3. Create Standard Shipment

            Console.WriteLine("\n===== Standard Shipment =====");

            Console.WriteLine("Enter Tracking Code:");
            string standardCode = Console.ReadLine();

            Console.WriteLine("Enter Description:");
            string standardDescription = Console.ReadLine();

            Console.WriteLine("Enter Weight:");
            decimal standardWeight = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Enter Delivery Fee:");
            decimal standardFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress address1 = ReadAddress();

            StandardShipment standardShipment =
                new StandardShipment(
                    standardCode,
                    standardDescription,
                    standardWeight,
                    standardFee,
                    address1
                );


            // 4. Create Express Shipment

            Console.WriteLine("\n===== Express Shipment =====");

            Console.WriteLine("Enter Tracking Code:");
            string expressCode = Console.ReadLine();

            Console.WriteLine("Enter Description:");
            string expressDescription = Console.ReadLine();

            Console.WriteLine("Enter Weight:");
            decimal expressWeight = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Enter Delivery Fee:");
            decimal expressFee = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Enter Extra Fee:");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress address2 = ReadAddress();

            ExpressShipment expressShipment =
                new ExpressShipment(
                    expressCode,
                    expressDescription,
                    expressWeight,
                    expressFee,
                    address2,
                    extraFee
                );


            // 5. Create International Shipment

            Console.WriteLine("\n===== International Shipment =====");

            Console.WriteLine("Enter Tracking Code:");
            string internationalCode = Console.ReadLine();

            Console.WriteLine("Enter Description:");
            string internationalDescription = Console.ReadLine();

            Console.WriteLine("Enter Weight:");
            decimal internationalWeight = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Enter Delivery Fee:");
            decimal internationalFee = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Enter Destination Country:");
            string country = Console.ReadLine();

            Console.WriteLine("Enter Customs Fee:");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress address3 = ReadAddress();

            InternationalShipment internationalShipment =
                new InternationalShipment(
                    internationalCode,
                    internationalDescription,
                    internationalWeight,
                    internationalFee,
                    address3,
                    country,
                    customsFee
                );


            // 6. Add Shipments to DeliveryCenter

            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);


            // 7. Print All Shipments

            Console.WriteLine("\n===== All Shipments =====");

            center.PrintAllShipments();


            // 8. DeliveryHelper

            Console.WriteLine("\n===== Delivery Helper =====");

            DeliveryHelper.PrintShipmentDetails(standardShipment);
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            DeliveryHelper.PrintShipmentDetails(internationalShipment);


            // 9. Update Weight

            Console.WriteLine("\n===== Update Weight =====");

            Console.WriteLine("Enter New Weight:");
            decimal newWeight = decimal.Parse(Console.ReadLine());

            standardShipment.UpdateWeight(newWeight);

            Console.WriteLine(
                $"Updated Weight: {standardShipment.Weight}"
            );

            Console.WriteLine("Enter Extra Packing Weight:");
            decimal packingWeight = decimal.Parse(Console.ReadLine());

            standardShipment.UpdateWeight(
                newWeight,
                packingWeight
            );

            Console.WriteLine(
                $"Weight After Packing: {standardShipment.Weight}"
            );


            // 10. Shipment Array and Polymorphism

            Console.WriteLine("\n===== Shipment Array =====");

            Shipment[] shipments =
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            foreach (Shipment shipment in shipments)
            {
                shipment.printShipment();
            }


            // 11. Sealed Class

            Console.WriteLine("\n===== Completed Shipment =====");

            Console.WriteLine("Enter Tracking Code:");
            string completedCode = Console.ReadLine();

            Console.WriteLine("Enter Description:");
            string completedDescription = Console.ReadLine();

            Console.WriteLine("Enter Weight:");
            decimal completedWeight = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Enter Delivery Fee:");
            decimal completedFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress completedAddress = ReadAddress();

            CompletedShipment completedShipment =
                new CompletedShipment(
                    completedCode,
                    completedDescription,
                    completedWeight,
                    completedFee,
                    completedAddress
                );

            completedShipment.printShipment();


            // 12. Sealed Method

            Console.WriteLine("\n===== Priority International Shipment =====");

            Console.WriteLine("Enter Tracking Code:");
            string priorityCode = Console.ReadLine();

            Console.WriteLine("Enter Description:");
            string priorityDescription = Console.ReadLine();

            Console.WriteLine("Enter Weight:");
            decimal priorityWeight = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Enter Delivery Fee:");
            decimal priorityFee = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Enter Destination Country:");
            string priorityCountry = Console.ReadLine();

            Console.WriteLine("Enter Customs Fee:");
            decimal priorityCustomsFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress priorityAddress = ReadAddress();

            PriortyinternationalShipment priorityShipment =
                new PriortyinternationalShipment(
                    priorityCode,
                    priorityDescription,
                    priorityWeight,
                    priorityFee,
                    priorityAddress,
                    priorityCountry,
                    priorityCustomsFee
                );

            priorityShipment.GenerateCustomerReport();


            Console.ReadKey();
        }


        // Read Delivery Address

        static DeliveryAddress ReadAddress()
        {
            Console.WriteLine("Enter City:");
            string city = Console.ReadLine();

            Console.WriteLine("Enter Street:");
            string street = Console.ReadLine();

            Console.WriteLine("Enter Building Number:");
            int number = int.Parse(Console.ReadLine());

            return new DeliveryAddress(city, street, number);
        }
    }
}