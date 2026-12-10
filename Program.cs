using System;
namespace SmartDeliverySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question(1)
            /* Part 01 - Question 1
               Consider the following code:
               public struct DeliveryAddress { public string City; public string Street; }
               public class Customer { public string Name; }

               a) What happens when a DeliveryAddress variable is copied into another variable
                  and the copy is modified?
               b) What happens when a Customer variable is copied into another variable
                  and one variable modifies the object?
            */
            // ANSWER :
            // a) DeliveryAddress is a STRUCT (value type): copying creates a completely
            //    independent copy of the data. Modifying the copy does NOT affect the original.
            //
            // b) Customer is a CLASS (reference type): copying copies only the reference,
            //    so both variables point to the SAME object in the heap.
            //    Modifying the object through one variable is visible through the other.


            //DemoAddress a1 = new DemoAddress { City = "Cairo", Street = "Tahrir" };
            //DemoAddress a2 = a1;                                            // copy of the values
            //a2.City = "Giza";
            //Console.WriteLine($"Struct => a1: {a1.City}, a2: {a2.City}");   // Cairo, Giza

            //DemoCustomer c1 = new DemoCustomer { Name = "Ali" };
            //DemoCustomer c2 = c1;                                           // copy of the reference
            //c2.Name = "Omar";
            //Console.WriteLine($"Class  => c1: {c1.Name}, c2: {c2.Name}");   // Omar, Omar
            #endregion
            #region Question(2)
            /* Part 01 - Question 2
               Consider the following struct:
               public struct Shipment
               {
                   public string Description;
                   public double Weight;
                   public decimal DeliveryFee;
               }

               a) Identify at least three problems with this design from an encapsulation perspective.
               b) How can private fields and public properties improve this design?
            */
            // ANSWER :
            //a) Problems:
            //1 - All fields are public, so any code can read / write them directly(no control).
            //    2- No validation: Weight or DeliveryFee can be negative/zero,
            //       and Description can be null, empty or whitespace.
            //    3- No way to make a value read-only (e.g.a tracking code) or restrict who can set it
            //       (e.g.DeliveryFee should only be changed through a controlled method).
            //    4- The internal representation is exposed: changing a field's type/name later
            //       breaks every piece of code that uses it.
            //    5- Calculated values (like estimated cost) can't be kept consistent automatically.

            // b) Using private fields + public properties:
            //    1- Fields become hidden(private); the outside world only uses properties.
            //    2- The set accessor can validate the value and reject invalid data
            //       (keeping the previous valid value).
            //    3- We can make properties read-only(get only) or give them a private setter.
            //    4- We can change the internal implementation later without breaking users.
            //    5- We can add calculated properties(e.g.EstimatedCost) that are computed on request.
            #endregion
            #region Question(3)
            /* Part 02 - Practical - 1
               Create a DeliveryAddress struct with City (string), Street (string),
               BuildingNumber (int), a constructor that initializes all fields, and a
               GetFullAddress() method that returns the complete address as one string.
               Create one DeliveryAddress value, copy it into a second variable, modify the copy,
               and print both values to prove that the original did not change.
            */
            //DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            //DeliveryAddress copiedAddress = originalAddress;
            //copiedAddress.Street = "Makram Ebeid Street";
            //copiedAddress.BuildingNumber = 20;
            //Console.WriteLine("Original Address: " + originalAddress.GetFullAddress());
            //Console.WriteLine("Copied Address: " + copiedAddress.GetFullAddress());
            #endregion
            #region Question(4)
            /* Part 02 - Practical - 2
               Create a Shipment struct with private fields (TrackingCode, Description, Weight,
               DeliveryFee) and a public property Destination (DeliveryAddress).
               Validation rules:
                 - TrackingCode / Description cannot be null, empty, or whitespace.
                 - Weight and DeliveryFee must be greater than 0.
                 - If an invalid value is assigned, keep the previous valid value.
               Properties:
                 - TrackingCode: read-only from outside the struct.
                 - Description, Weight: read/write with validation.
                 - DeliveryFee: public getter and private setter.
                 - Destination: public read/write.
                 - EstimatedCost: calculated = DeliveryFee + (Weight * 5), not stored in a field.
            */
            //Shipment testShipment = new Shipment("T-1", "Phone", 2, 80, originalAddress);
            //testShipment.Weight = -5;               // invalid -> ignored
            //testShipment.Description = "   ";       // invalid -> ignored
            //Console.WriteLine($"Weight: {testShipment.Weight} (kept previous valid value)");
            //Console.WriteLine($"Description: {testShipment.Description} (kept previous valid value)");
            //Console.WriteLine($"Estimated Cost: {testShipment.EstimatedCost} EGP");
            #endregion
            #region Question(5)
            /* Part 02 - Practical - 2 (Constructor Overloading)
               Add constructor overloading to Shipment:
                 - First constructor receives only trackingCode and uses default values:
                   Description = "Unknown", Weight = 1, DeliveryFee = 50, and a default destination.
                 - Second constructor receives trackingCode, description, weight, deliveryFee, destination.
                 - Each constructor must initialize the object with valid data.
            */
            //Shipment defaultShipment = new Shipment("SH-000");
            //Shipment fullShipment = new Shipment("SH-001", "Book", 0.5, 30, originalAddress);
            //defaultShipment.PrintShipment();
            //Console.WriteLine();
            //fullShipment.PrintShipment();
            #endregion
            #region Question(6)
            /* Part 02 - Practical - 3
               Add the following methods to Shipment:
                 - UpdateDeliveryFee(decimal newFee): updates the fee only when newFee is greater than 0.
                 - PrintShipment(): prints all shipment information, including the estimated cost.
            */
            //fullShipment.UpdateDeliveryFee(-10);                                          // ignored
            //Console.WriteLine("Fee after invalid update: " + fullShipment.DeliveryFee);
            //fullShipment.UpdateDeliveryFee(60);                                           // accepted
            //Console.WriteLine("Fee after valid update: " + fullShipment.DeliveryFee);
            //fullShipment.PrintShipment();
            #endregion
            #region Question(7)
            /* Part 02 - Practical - 5
               Create a DeliveryCenter struct (as a struct for this assignment) that stores up to
               10 shipments using a private Shipment[] array.
                 - Integer indexer: returns the shipment at the given position, allows replacing a
                   shipment, getter returns default if index invalid, setter does nothing if invalid.
                 - String indexer: returns the first shipment with the matching tracking code,
                   or default if not found.
                 - AddShipment method: adds to the first available position, returns true if added,
                   false if the delivery center is full.
            */
            //DeliveryCenter testCenter = new DeliveryCenter();
            //Console.WriteLine("\n--- Question 7: DeliveryCenter Test ---");
            //Console.WriteLine("Add 1: " + testCenter.AddShipment(new Shipment("A-1")));
            //Console.WriteLine("Add 2: " + testCenter.AddShipment(new Shipment("A-2")));
            //Console.WriteLine("Index 1 => " + testCenter[1].TrackingCode);
            //Console.WriteLine("Index 50 (invalid) => " + (testCenter[50].TrackingCode ?? "default"));
            //Console.WriteLine("Search 'A-2' => " + testCenter["A-2"].TrackingCode);
            //Console.WriteLine("Search 'zzz' => " + (testCenter["zzz"].TrackingCode ?? "default"));
            #endregion
            #region Question(8)
            /* Part 02 - Practical - 6
               In Main, build a Console Application that:
                 a) Creates a DeliveryCenter.
                 b) Reads data for three shipments from the user.
                 c) Creates each Shipment and adds it to the DeliveryCenter.
                 d) Prints the three shipments using the integer indexer.
                 e) Asks the user to enter a tracking code.
                 f) Searches for the shipment using the string indexer.
                 g) Prints the shipment if found; otherwise prints: Shipment not found.
                 h) Demonstrates the DeliveryAddress struct copy behavior.
            */
            Console.WriteLine("\n================ Smart Delivery Management System ================");

            // a) Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();

            // b) + c) Read three shipments and add them
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i} Data");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                Console.Write("Weight: ");
                double.TryParse(Console.ReadLine(), out double weight);

                Console.Write("Delivery Fee: ");
                decimal.TryParse(Console.ReadLine(), out decimal fee);

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int.TryParse(Console.ReadLine(), out int building);

                DeliveryAddress destination = new DeliveryAddress(city, street, building);
                Shipment shipment = new Shipment(code, description, weight, fee, destination);

                if (center.AddShipment(shipment))
                    Console.WriteLine("\nShipment added successfully.");
                else
                    Console.WriteLine("\nDelivery center is full.");
            }

            // d) Print the three shipments using the integer indexer
            Console.WriteLine("\n--- All Shipments ---");
            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine();
            }

            // e) Ask for a tracking code
            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            // f) Search using the string indexer
            Shipment found = center[searchCode];

            // g) Print if found, otherwise "Shipment not found."
            if (found.TrackingCode != null)
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
            else
                Console.WriteLine("Shipment not found.");

            // h) Demonstrate the DeliveryAddress struct copy behavior
            Console.WriteLine("\n--- Struct Copy Test ---");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;
            Console.WriteLine("Original Address: " + original.GetFullAddress());
            Console.WriteLine("Copied Address: " + copy.GetFullAddress());
            #endregion

        }
    }
}
