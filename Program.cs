

using Ass_Opp_02;



/**Q1
 * 
 * 
**a)
     class` is a reference type stored on the heap supporting inheritance; `struct` is a value type copied by value with no class inheritance.

**b) 
     Classes avoid expensive copying of large data, support inheritance and polymorphism, and allow shared object state.

**Q2**
*
**a)  Shipment`
`     
 
**b) `ExpressShipment`
     

**c)  TrackingCode`
`     

**d)  Inheritance avoids code duplication, centralizes maintenance/validation, and enables polymorphism in `DeliveryCenter`. */





var center = new DeliveryCenter();

Console.Write("Enter Delivery Center Name: ");
center.CenterName = Console.ReadLine() ?? "Default Center";

var standard = ReadShipment("Standard") as StandardShipment ?? CreateStandard();
var express = ReadExpress();
var international = ReadInternational();

AddAndReport(center, standard);
AddAndReport(center, express);
AddAndReport(center, international);

center.PrintAllShipments();

Console.Write("Enter Tracking Code to Search: ");
var found = center[Console.ReadLine() ?? ""];
Console.WriteLine(found != null
    ? $"Found: {found.TrackingCode} - {found.Description}"
    : "Shipment not found.");

Console.Write("\nEnter Tracking Code to Remove: ");
string removeCode = Console.ReadLine() ?? "";
Console.WriteLine(center.RemoveShipment(removeCode)
    ? "Shipment Removed Successfully."
    : "Shipment not found.");

Console.WriteLine("\n==========================================");
Console.WriteLine("Remaining Shipments");
Console.WriteLine("==========================================");
center.PrintAllShipments();

static void AddAndReport(DeliveryCenter center, Shipment shipment)
{
    Console.WriteLine(center.AddShipment(shipment)
        ? "Shipment Added Successfully."
        : "Delivery Center is Full.");
}

static (string code, string desc, decimal weight, decimal fee, DeliveryAddress addr) ReadBaseData(string label)
{
    Console.WriteLine($"\n--- {label} Shipment ---");
    Console.Write("Tracking Code: "); var code = Console.ReadLine() ?? "";
    Console.Write("Description: "); var desc = Console.ReadLine() ?? "";
    Console.Write("Weight: "); decimal.TryParse(Console.ReadLine(), out var weight);
    Console.Write("Delivery Fee: "); decimal.TryParse(Console.ReadLine(), out var fee);
    Console.Write("City: "); var city = Console.ReadLine() ?? "";
    Console.Write("Street: "); var street = Console.ReadLine() ?? "";
    Console.Write("Building Number: "); int.TryParse(Console.ReadLine(), out var building);
    return (code, desc, weight, fee, new DeliveryAddress(city, street, building));
}

static Shipment ReadShipment(string label)
{
    var d = ReadBaseData(label);
    return new StandardShipment(d.code, d.desc, d.weight, d.fee, d.addr);
}

static StandardShipment CreateStandard() =>
    new("SH001", "Laptop", 3m, 80m, new DeliveryAddress("Cairo", "Tahrir Street", 15));

static ExpressShipment ReadExpress()
{
    var d = ReadBaseData("Express");
    Console.Write("Extra Fee: "); decimal.TryParse(Console.ReadLine(), out var extraFee);
    return new ExpressShipment(d.code, d.desc, d.weight, d.fee, d.addr, extraFee);
}

static InternationalShipment ReadInternational()
{
    var d = ReadBaseData("International");
    Console.Write("Destination Country: "); var country = Console.ReadLine() ?? "";
    Console.Write("Customs Fee: "); decimal.TryParse(Console.ReadLine(), out var customsFee);
    return new InternationalShipment(d.code, d.desc, d.weight, d.fee, d.addr, country, customsFee);
}