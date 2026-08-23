using DeliveryManagementSystem.Struct;
using System.Reflection.Metadata;

namespace DeliveryManagementSystem
{
    internal class Program
    {
        #region Q1
        //a) What happens when you assign one object variable to another object variable?
        // both variables reference the same object in memory.
        // Any changes made through one variable will be reflected when accessing the object through the other variable.


        //b) Does assigning one object to another create a new object? Explain?
        //No , assigning one object variable to another does not create a new object.
        //It simply creates a new reference to the same object in memory
        //. Both variables point to the same instance, so changes made through one variable will affect the other.
        //refrence copy != object copy



        //c) What is the difference between copying an object and copying its reference?
        //Copying an object creates a new instance of the object with its own memory allocation.
        //Copying a reference means that both variables point to the same object in memory,
        //and changes made through one variable will affect the other.


        #endregion


        #region Q2
        //a) What is a Shallow Copy?
        //create a new object that is a copy of the original object,
        //and if the original object contains reference-type members, the shallow copy
        //will still reference the same objects in memory as the original object.



        //b) What is a Deep Copy?
        //create a new object that is a copy of the original object,
        //and the deep copy duplicates all the fields of the original object, including any "Reference-type members".




        //c) What happens to reference-type members when a Shallow Copy is created?
        //When a Shallow Copy is created, the reference-type members of the original object are not duplicated.
        //new object is created, but reference-type fields still point to the "Same" objects in memory




        //d) What happens to reference-type members when a Deep Copy is created?
        //we create a new object that is a copy of the original object, and the deep copy
        //duplicates all the fields of the original object, including any reference-type members.
        //the referenced objects are also duplicated




        //e) Give one situation where Deep Copy would be safer than Shallow Copy.
        //Deep Copy would be safer than Shallow Copy in situations
        //where the original object contains mutable reference-type members.

        #endregion



        #region Q3
        //a) What is a static field, and how is it different from an instance field?
        //instance field Every object has its own copy.
        // Static field All objects share one copy.




        //b) What is a static method? Can a static method directly access instance members?
        //No , static methods cannot directly access instance members because they belong to
        //the class itself rather than any specific instance of the class.




        //c) What is a static constructor, and when is it executed?
        //is a constructor special method related to the class itself rather than any specific instance of the class.
        //static constructor must not be called manually


        //d) What is a static class? Can you create an object from a static class?
        //static class is a class that cannot be instantiated and can only contain static members.
        //no , you cannot create an object from a static class because it is not meant to be instantiated.

        #endregion



        #region Q4
        //a) What is an Extension Method?
        //extention method is a special kind of static method that allows to add new methods to existing
        //types without modifying their source code or creating a new derived type.


        //b) What keyword must be used in the first parameter of an extension method?
        //this



        //c) Where must an extension method be declared?
        //extion method must be declared in a static class, and the method itself must also be static.




        //d) Can an extension method access private members of the class it extends?
        //NO , extension methods cannot access private members of the class they extend because they are defined outside
        //the class and do not have direct access to its internal implementation details.
        #endregion


        #region Q5
        //a) What is a Partial Class?
        //partial class is a class that can be split across multiple files,
        //allowing developers to organize and manage large classes more effectively.





        //b) Why would a developer split one class into multiple files?
        //to reduce complexity, improve maintainability, and facilitate
        //collaboration among multiple developers working on the same class.





        //c) What is a Partial Method?
        //is a method that is declared in one part of a
        //partial class or struct and can be implemented
        //in another part of the same partial class or struct.




        //d) What happens if a declared partial method has no implementation?
        //If a declared partial method has no implementation,
        //the compiler will remove the method declaration and any calls to it during compilation.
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
            "MobilePhone",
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
          "cairo",
          100m);
            center.AddShipment(internationalShipment);

            Shipment[] shipments = { standardShipment1, expressShipment2, internationalShipment };
            center.PrintAllShipments();

            Console.WriteLine("Printing Using DeliveryHelper \n");

            DeliveryHelper.PrintShipmentDetails(standardShipment1);
            DeliveryHelper.PrintShipmentDetails(expressShipment2);
            DeliveryHelper.PrintShipmentDetails(internationalShipment);


          //update object copying 

            Shipment assignedShipment = standardShipment1;

            Console.WriteLine("Object Copying");
            Console.WriteLine($"Original Shipment : {standardShipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
            Console.WriteLine($"Same Object : {object.ReferenceEquals(standardShipment1, assignedShipment)}");

            Shipment copiedShipment = standardShipment1.CopyShipment();
            Console.WriteLine($"Copied Shipment : {copiedShipment.TrackingCode}");
            Console.WriteLine($"Same Object : {object.ReferenceEquals(standardShipment1, copiedShipment)}");


            //shallow copy 

            Shipment shallowShipment = standardShipment1.ShallowCopy();
            Console.WriteLine($"Same Shipment Object : {object.ReferenceEquals(standardShipment1, shallowShipment)}");
            Console.WriteLine($"Original City : {standardShipment1.Destination.city}");
            Console.WriteLine($"Copied City : {shallowShipment.Destination.city}");

            shallowShipment.Destination.city = "Cairo";

            Console.WriteLine("\nAfter changing copied address");

            Console.WriteLine($"Original City : {standardShipment1.Destination.city}");
            Console.WriteLine($"Copied City : {shallowShipment.Destination.city}");

            Console.WriteLine(
                $"{object.ReferenceEquals(standardShipment1.Destination, shallowShipment.Destination)}"
            ); // same object reference



            //deep copying

            Shipment  DeepShipment = standardShipment1.DeepCopy();
            Console.WriteLine($"Original City : {standardShipment1.Destination.city}");
            Console.WriteLine($"Copied City : {DeepShipment.Destination.city}");


            Console.WriteLine("\nAfter changing copied address");

            DeepShipment.Destination.city = "Giza";
            Console.WriteLine($"Original City : {standardShipment1.Destination.city}");
            Console.WriteLine($"Copied City : {DeepShipment.Destination.city}");

            Console.WriteLine(
               $"{object.ReferenceEquals(standardShipment1.Destination, DeepShipment.Destination)}"
               );



            //static
            Console.WriteLine( $"Total Shipments: {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSystemTitle();

            //extenstion 

            Console.WriteLine(standardShipment1.GetSummary());

            Console.WriteLine(
                $"Is Delivered? {standardShipment1.IsDelivered()}"
            );


            standardShipment1.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine(standardShipment1.GetTrackingStatus());
            Console.WriteLine(standardShipment1.GetSummary());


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
          "Maddi",
          70m);

          

        }

    }
}
