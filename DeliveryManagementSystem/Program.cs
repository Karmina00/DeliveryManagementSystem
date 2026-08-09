using DeliveryManagementSystem.Struct;

namespace DeliveryManagementSystem
{
    internal class Program
    {
        #region q1
        //deffrenece between class and struct?


        //class is reference type and struct is value type
        //struct is stored in stack and class is stored in heap
        //struct copies the values when assigned to another variable and
        //class copies the reference when assigned to another variable

        //b -- Why are classes more suitable than structs for large applications?


        //classes are more suitable than structs for large applications because classes can have methods, properties, and events,
        //while structs can only have fields and methods.
        #endregion


        #region q2
        //a-Which class is the parent class?
        //Shipment -- parent 

        //b) Which class is the child class?
        //expressShipment -- child

        //c) What members are inherited by ExpressShipment?
        //trackingcode

        //d) Why is inheritance better than duplicating the same code in multiple classes?
        //reduces code duplication, and makes the code easier to maintain and modify



        #endregion


        static void Main(string[] args)
        {
            DeliveryAddress Address1 = new DeliveryAddress("Giza", "ElGiza Street", 12);

            //Console.WriteLine(Address1.city);
            //Console.WriteLine(Address1.street);
            //Console.WriteLine(Address1.buildingNumber);

            //Console.WriteLine(Address1.GetFullAddress());


            DeliveryAddress Address2 = new DeliveryAddress("Cairo", "Elm3ady Street", 8);
            //Address2 = Address1;
            //Address2.buildingNumber = 20;
            //Address2.street = "sea street";
            //Address2.city = "Alex";


            //copy values from address1 to address2


            //Console.WriteLine($"After Copy: {Address1}");
            //Console.WriteLine($"After Copy: {Address2}");
            //Address1 not changing

            StandardShipment standardShipment = new StandardShipment(
              "SH-101","Laptop",  3, 100m, Address1 );
            DeliveryCenter center = new DeliveryCenter("Giza Center");
            center.AddShipment(standardShipment);
            ExpressShipment expressShipment = new ExpressShipment(
                    "SH-102", "Phone",2, 100m, Address2, 30m );

            center.AddShipment(expressShipment);


            center.PrintAllShipments();

        }

    }
}
