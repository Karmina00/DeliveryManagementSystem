using DeliveryManagementSystem.Struct;

namespace DeliveryManagementSystem
{
    internal class Program
    {
        #region Q1
        //What is the difference between Method Overloading and Method Overriding?
        //method overloading is when you have multiple methods with the same name but different parameters in the same class.
        //Method overriding is when a subclass provides a specific implementation of a method that is already defined in its superclass.

        //What is the difference between Static Binding and Dynamic Binding?
        //Static binding
        //when the method called is determined at compile time,
        //while dynamic binding 
        //the method called is determined at runtime.
        #endregion

        #region Q2
        //What is the purpose of the sealed keyword when applied to a class?
        //The sealed keyword is used to prevent a class from being inherited.

        //What is the difference between a sealed class and a sealed method
        //A sealed class cannot be inherited, while a sealed method can be overridden in a derived class
        //but cannot be further overridden in any subclass.

        //Can a sealed method be overridden? Why?
        //no
        // cannot be further overridden in any subclass.
        #endregion


        static void Main(string[] args)
        {
            Console.WriteLine("Delivery Center \n");
            Driver driver1 = new Driver(1, "Ahmed", "0101234444");
            DeliveryAddress Address1 = new DeliveryAddress("Giza", "ElGiza Street", 12);
            DeliveryAddress Address2 = new DeliveryAddress("Cairo", "Elm3ady Street", 8);
            //Console.WriteLine(driver2);

            //Console.WriteLine(Address1.city);
            //Console.WriteLine(Address1.street);
            //Console.WriteLine(Address1.buildingNumber);

            //Console.WriteLine(Address1.GetFullAddress());



            //Address2 = Address1;
            //Address2.buildingNumber = 20;
            //Address2.street = "sea street";
            //Address2.city = "Alex";


            //copy values from address1 to address2


            //Console.WriteLine($"After Copy: {Address1}");
            //Console.WriteLine($"After Copy: {Address2}");
            //Address1 not changing

            StandardShipment standardShipment1 =
            new StandardShipment(
            "SH001",
            "Laptop",
             3,
             80m,
            Address1);

            DeliveryCenter center = new DeliveryCenter("Giza Center", driver1);
            center.AddShipment(standardShipment1);


            ExpressShipment expressShipment2 =
            new ExpressShipment(
            "SH002",
            "Mobile Phone",
             2,
            60m,
            Address2,
            30m);
            center.AddShipment(expressShipment2);



            InternationalShipment internationalShipment =
            new InternationalShipment(
           "SH003",
           "Television",
            8,
           120m,
          Address1,
          "Germany",
          100m);
            center.AddShipment(internationalShipment);

            Shipment[] shipments = { standardShipment1, expressShipment2, internationalShipment };
            center.PrintAllShipments();

            Console.WriteLine("Printing Using DeliveryHelper \n");

            DeliveryHelper.PrintShipmentDetails(standardShipment1);
            DeliveryHelper.PrintShipmentDetails(expressShipment2);
            DeliveryHelper.PrintShipmentDetails(internationalShipment);

            Console.WriteLine("Updating Weight\n");

            Console.WriteLine($"Original Weight : {standardShipment1.Weight} KG");

            standardShipment1.UpdateWeight(5);

            Console.WriteLine($"Updated Weight : {standardShipment1.Weight} KG");

            expressShipment2.UpdateWeight(4, 3.5m);
            Console.WriteLine($"Updated Weight After Packing : {standardShipment1.Weight} KG");



            Console.WriteLine("Printing Using Shipment[]\n");

            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
            }

            CompletedShipment completedShipment =
            new CompletedShipment(
           "SH004",
          "Tablet",
           2,
          100m,
          Address2);

            PriorityInternationalShipment priorityShipment =
            new PriorityInternationalShipment(
           "SH005",
           "Laptop",
            5,
            200m,
           Address1,
          "Germany",
          70m);

            Console.WriteLine(
                priorityShipment.GenerateCustomsReport());




        }

    }
}
