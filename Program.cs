using System;
namespace SmartDeliverySystem;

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

          
            DemoAddress a1 = new DemoAddress { City = "Cairo", Street = "Tahrir" };
            DemoAddress a2 = a1;                                            // copy of the values
            a2.City = "Giza";
            Console.WriteLine($"Struct => a1: {a1.City}, a2: {a2.City}");   // Cairo, Giza

            DemoCustomer c1 = new DemoCustomer { Name = "Ali" };
            DemoCustomer c2 = c1;                                           // copy of the reference
            c2.Name = "Omar";
            Console.WriteLine($"Class  => c1: {c1.Name}, c2: {c2.Name}");   // Omar, Omar
            #endregion

        }
    }

