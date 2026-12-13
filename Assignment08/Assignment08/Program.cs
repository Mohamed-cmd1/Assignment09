using System;
using Assignment08;
using System.Text.Json;
using System.Xml.Linq;
using System.Data.SqlTypes;



#region Theoretical Questions

//Q1: Object Copying
//Object Copying
//a) What happens when you assign one object variable to another object variable?
//  both variables will reference the same object in memory. 
//b) Does assigning one object to another create a new object? Explain.
//  No, it does not create a new object. It simply copies the reference to the existing object, so both variables point to the same object in memory.
//c) What is the difference between copying an object and copying its reference?
//  Copying an object creates a new instance with the same values, while copying its reference only copies the memory address of the object.

//Q2: Shallow Copy vs Deep Copy
//a) What is a Shallow Copy?
//  A Shallow Copy creates a new object, but it copies the references of the original object's reference-type members. This means that both the original and the copied object share the same reference-type members, so changes made to those members in one object will affect the other.

//b) What is a Deep Copy?
//  A Deep Copy creates a new object and recursively copies all the reference-type members, creating independent instances of each referenced object.

//c) What happens to reference-type members when a Shallow Copy is created?
//  The reference-type members are copied, but they still point to the same objects in memory.

//d) What happens to reference-type members when a Deep Copy is created?
//  The reference-type members are copied, and new instances of each referenced object are created.
//e) Give one situation where Deep Copy would be safer than Shallow Copy.

//  When you want to ensure that modifications to the copied object do not affect the original  object, especially if the reference-type members contain mutable data.

//Q3: Static Members
//a) What is a static field, and how is it different from an instance field?
//  A static field is a variable that belongs to the class itself rather than to any specific instance of the class. It is shared among all instances of the class. An instance field, on the other hand, belongs to a specific object and each object has its own copy of the instance field.

//b) What is a static method? Can a static method directly access instance members?
//  A static method belongs to the class itself and cannot directly access instance members. It can only access static members.

//c) What is a static constructor, and when is it executed?
//  A static constructor is a special method that initializes static fields of a class. It is executed automatically before any instance of the class is created or any static members are accessed.
//d) What is a static class? Can you create an object from a static class?
//  A static class is a class that cannot be instantiated. It can only contain static members. You cannot create an object from a static class.

//Q5,Q5 not explain it in section.
#endregion
// One center for all shipments
DeliveryCenter center = new DeliveryCenter();

#region // Standard Shipment

Console.WriteLine("\nEnter Standard Shipment Data");

Console.Write("Tracking code: ");
string trackingCode = Console.ReadLine();

Console.Write("Description: ");
string description = Console.ReadLine();

Console.Write("Weight: ");
decimal weight = decimal.Parse(Console.ReadLine());

Console.Write("Delivery fee: ");
decimal deliveryFee = decimal.Parse(Console.ReadLine());

Console.Write("City: ");
string city = Console.ReadLine();

Console.Write("Street: ");
string street = Console.ReadLine();

Console.Write("Building number: ");
int buildingNumber = int.Parse(Console.ReadLine());

DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);

StandardShipment standardShipment = new StandardShipment(
    trackingCode,
    description,
    weight,
    deliveryFee,
    destination);

Console.WriteLine(center.AddShipment(standardShipment)
    ? "StandardShipment added successfully."
    : "Could not add shipment.");


#endregion

#region // Express Shipment

Console.WriteLine("\nEnter Express Shipment Data");

Console.Write("Tracking code: ");
string trackingCode02 = Console.ReadLine();

Console.Write("Description: ");
string description02 = Console.ReadLine();

Console.Write("Weight: ");
decimal weight02 = decimal.Parse(Console.ReadLine());

Console.Write("Delivery fee: ");
decimal deliveryFee02 = decimal.Parse(Console.ReadLine());

Console.Write("City: ");
string city02 = Console.ReadLine();

Console.Write("Street: ");
string street02 = Console.ReadLine();

Console.Write("Building number: ");
int buildingNumber02 = int.Parse(Console.ReadLine());

DeliveryAddress destination02 = new DeliveryAddress(city02, street02, buildingNumber02);

Console.Write("Extra fee: ");
decimal extraFee02 = decimal.Parse(Console.ReadLine());

ExpressShipment expressShipment = new ExpressShipment(
    trackingCode02,
    description02,
    weight02,
    deliveryFee02,
    destination02,
    extraFee02);

Console.WriteLine(center.AddShipment(expressShipment)
    ? "ExpressShipment added successfully."
    : "Could not add shipment.");

#endregion

#region // International Shipment

Console.WriteLine("\nEnter International Shipment Data");

Console.Write("Tracking code: ");
string trackingCode03 = Console.ReadLine();

Console.Write("Description: ");
string description03 = Console.ReadLine();

Console.Write("Weight: ");
decimal weight03 = decimal.Parse(Console.ReadLine());

Console.Write("Delivery fee: ");
decimal deliveryFee03 = decimal.Parse(Console.ReadLine());

Console.Write("City: ");
string city03 = Console.ReadLine();

Console.Write("Street: ");
string street03 = Console.ReadLine();

Console.Write("Building number: ");
int buildingNumber03 = int.Parse(Console.ReadLine());

DeliveryAddress destination03 = new DeliveryAddress(city03, street03, buildingNumber03);

Console.Write("Customs fee: ");
decimal customsFee = decimal.Parse(Console.ReadLine());

InternationalShipment internationalShipment = new InternationalShipment(
    trackingCode03,
    description03,
    weight03,
    deliveryFee03,
    destination03,
    customsFee);

Console.WriteLine(center.AddShipment(internationalShipment)
    ? "InternationalShipment added successfully."
    : "Could not add shipment.");


#endregion

#region // Print shipments using the integer indexer

Console.WriteLine("\n--- All Shipments ---");

for (int i = 0; i < 3; i++)
{
    Shipment shipment = center[i];
    if (shipment != null)
    {
        shipment.PrintShipment();
        Console.WriteLine("========================================");
        Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
        Console.WriteLine("========================================");
    }
}

#endregion

#region // Print tracking status using the ITracking interface

Console.WriteLine("==============================");
Console.WriteLine("Tracking Statuses:");

ITracking[] trackables = { standardShipment, expressShipment, internationalShipment };

foreach (ITracking t in trackables)
{
    Console.WriteLine(t.GetTrackStatus());
}

#endregion

#region // Print insurance using the IInsurable interface

Console.WriteLine("\nInsurance:");

IInsurable[] insurables = { standardShipment, expressShipment, internationalShipment };

foreach (IInsurable item in insurables)
{
    string name = item.GetType().Name.Replace("Shipment", "");
    Console.WriteLine($"{name} Shipment Insurance : {item.CalculateInsurance():F2} EGP");

   
}

// Counter proves no new object was created
#endregion


#region copy 
// Object copy (CopyShipment): a different Shipment object   // not valid when use shipment abstract
Shipment shipment1 = standardShipment;
//Console.WriteLine("Object Copy");
//Shipment copied = Shipment.CopyShipment(shipment1);
//Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
//Console.WriteLine($"Copied Shipment : {copied.TrackingCode}");
//Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, copied)}");   // False

// Shallow copy: new Shipment, SAME DeliveryAddress
string originalAddress = shipment1.Destination.City;
Shipment shipment3 = shipment1.ShallowCopy();
DeliveryUtilities.PrintSeparator();
Console.WriteLine("\nshallow copy");
DeliveryUtilities.PrintSeparator();
Console.WriteLine($"\nSame Shipment Object : {ReferenceEquals(shipment1, shipment3)}");
Console.WriteLine($"\nSame DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shipment3.Destination)}");

Console.WriteLine("\nChanging copied shipment address...");

shipment3.Destination.City = "Giza";
Console.WriteLine($"\nOriginal Shipment Address : {shipment1.Destination.City}");
shipment1.Destination.City = originalAddress;

// Deep copy: new Shipment AND new DeliveryAddress
Shipment shipment4 = shipment1.DeepCopy();
DeliveryUtilities.PrintSeparator();
Console.WriteLine("\nDeep copy");
DeliveryUtilities.PrintSeparator();
Console.WriteLine($"\nSame Shipment Object : {ReferenceEquals(shipment1, shipment4)}");
Console.WriteLine($"\nSame DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shipment4.Destination)}");

Console.WriteLine("\nChanging copied shipment address...");
shipment4.Destination.City = "Giza";
Console.WriteLine($"\nOriginal Shipment Address : {shipment1.Destination.City}");
Console.WriteLine($"\nCopied Shipment Address : {shipment4.Destination.City}");

Console.WriteLine($"\nTotal Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

#endregion

DeliveryUtilities.PrintSystemTitle();
#region testing copy and reference assignment
//Shipment copy01 = new Shipment(
//    "123456",
//    "Sample Shipment",
//    2.5m,
//    10.0m,
//    new DeliveryAddress("cairo", "Egypt", "123 Main St", "12345")
//);
//// Reference assignment: same object
//Shipment copy02 = copy01;
//copy02.Weight = 10.5m;
//copy02.Destination.City = "New City";

//Console.WriteLine("object Copy:");
//Console.WriteLine($"{copy01.Weight} {copy01.Destination.City}");
//Console.WriteLine($"{copy02.Weight} {copy02.Destination.City}");

//Console.WriteLine("==============================");

//// Shallow copy: new Shipment, same DeliveryAddress
//Shipment copy03 = copy01.ShallowCopy();
//copy03.Weight = 15.0m;
//copy03.Destination.City = "Giza";

//Console.WriteLine("Shallow Copy:");
//Console.WriteLine($"{copy01.Weight} {copy01.Destination.City}");
//Console.WriteLine($"{copy03.Weight} {copy03.Destination.City}");

//Console.WriteLine("==============================");

//// Deep copy: new Shipment, new DeliveryAddress
//Shipment copy04 = copy01.DeepCopy();
//copy04.Weight = 15.0m;
//copy04.Destination.City = "Giza";

//Console.WriteLine("Deep Copy:");
//Console.WriteLine($"{copy01.Weight} {copy01.Destination.City}");
//Console.WriteLine($"{copy04.Weight} {copy04.Destination.City}");

#endregion
