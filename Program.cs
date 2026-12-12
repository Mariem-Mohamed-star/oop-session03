namespace OOP_Session03;
class Program
{
    static void Main()
    {
        #region Q1
        //a- overloading : method with the same name but different parameters(numbers,types,order) each one with different implementation the compiler decides
        //which to excute in the compile time depending on arguments
        //overriding : method with the same signature each one with different implementation the compiler decides
        //which to excute in the run time depending on the actaual type of the object

        //b-static Binding : happens in compile time debending on the refrence (overloading , hidding ,static ,non virtual methods), faster, by compiler
        //dynamic binding : happens in the runtime depending on the actual type (overriding , abstract methods , interface methods), slowe, by clr

        #endregion

        #region Q2
        //a,b-sealed class : class that cannot inherite from it
        //sealed method : used when we want to prevent overriding an override method from derived classes

        //c-No, to prevent unsafe maniuplution, improve performane, more readable
        #endregion

        #region practical
        Console.Write("Driver id: ");
        string driverId=Console.ReadLine();
        Console.Write("Full name: ");
        string fullName=Console.ReadLine();
        Console.Write("Phone number: ");
        string phoneNumber=Console.ReadLine();
        Driver driver = new(driverId, fullName,phoneNumber);
        Console.Write($"Center name: ");
        string centerName=Console.ReadLine();
        DeliveryCenter deliveryCenter = new(centerName);
        deliveryCenter.Driver=driver;

        StandardShipment standardShipment;
        ExpressShipment expressShipment;
        InternationalShipment internationalShipment;
        string trackingCode, description;
        decimal weight = default, deliveryFee = default;
        string City, Street;
        int BuildingNumber = default;
        Console.Write("Tracking Code: ");
        trackingCode = Console.ReadLine();
        Console.Write("Description: ");
        description = Console.ReadLine();
        Console.Write("Weight: ");
        bool valid = decimal.TryParse(Console.ReadLine(), out decimal w);
        if (valid) weight = w;
        Console.Write("Delivery Fee: ");
        valid = decimal.TryParse(Console.ReadLine(), out decimal d);
        if (valid) deliveryFee = d;
        Console.Write("City: ");
        City = Console.ReadLine();
        Console.Write("Street: ");
        Street = Console.ReadLine();
        Console.Write("BuildingNumber: ");
        valid = int.TryParse(Console.ReadLine(), out int s);
        if (valid) BuildingNumber = s;
        DeliveryAddress destination = new(City, Street, BuildingNumber);
        decimal ExtraFee = default;
        Console.Write("Extra Fee: ");
        valid = decimal.TryParse(Console.ReadLine(), out decimal e);
        if (valid) ExtraFee = e;
        decimal CustomsFee = default;
        Console.Write("Customs Fee: ");
        valid = decimal.TryParse(Console.ReadLine(), out decimal f);
        if (valid) CustomsFee = f;
        string DestinationCountry;
        Console.Write("Destination Country: ");
        DestinationCountry = Console.ReadLine();
        internationalShipment = new InternationalShipment(trackingCode, description, weight, deliveryFee, destination, DestinationCountry, CustomsFee);
        expressShipment = new ExpressShipment(trackingCode, description, weight, deliveryFee, destination, ExtraFee);
        standardShipment = new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
        deliveryCenter.AddShipment(internationalShipment);
        deliveryCenter.AddShipment(expressShipment);
        deliveryCenter.AddShipment(standardShipment);
        deliveryCenter.PrintAllShipments();
        DeliveryHelper.PrintShipmentDetails(internationalShipment);
        DeliveryHelper.PrintShipmentDetails(expressShipment);
        DeliveryHelper.PrintShipmentDetails(standardShipment);
        Console.Write("update weight: ");
        valid = decimal.TryParse(Console.ReadLine(), out w);
        decimal updateWeight = valid ? w : default;
        internationalShipment.weight_update(updateWeight);
        Console.WriteLine($"After updeate: {internationalShipment.Weight}");
        Console.Write("Extra packing: ");
        valid = decimal.TryParse(Console.ReadLine(), out w);
        decimal extraPacking = valid ? w : default;
        internationalShipment.weight_update(updateWeight,extraPacking);
        Console.WriteLine($"After updeate: {internationalShipment.Weight}");
        Console.WriteLine("---------------------------------------------------");
        Shipment[] shipments = new Shipment[3];
        shipments[0]=internationalShipment;
        shipments[1]=expressShipment;
        shipments[2]=standardShipment;
        foreach (Shipment shipment in shipments)
        {
            shipment.PrintShipment();
            Console.WriteLine("---------------------------------------------------");
        }

        //sealed class : class that cannot inherite from it
        //sealed method : used when we want to prevent overriding an override method from derived classes

        #endregion

    }
}