using DeliveryManagementSystem.Struct;

namespace DeliveryManagementSystem
{
    internal class Program
    {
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

            Shipment shipment1 = new Shipment("SH-101", "Laptop", 3, 100m, Address1);

            shipment1.PrintShipment();

            

            Shipment shipment2 = new Shipment("SH-102", "Laptop", 53, 10m, Address2);

            shipment2.PrintShipment();




        }

    }
}
