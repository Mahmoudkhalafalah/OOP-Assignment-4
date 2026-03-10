using OOP_Assignment_3;
using System.Diagnostics.CodeAnalysis;

namespace OOP_Assignment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1
            //static binding vs dynamic binding 
            //static binding is when the method to be called is determined at compile time,
            //while dynamic binding is when the method to be called is determined at runtime.
            // when does each occur?
            //static binding occurs when the method is not overridden in a derived class,
            //while dynamic binding occurs when the method is overridden in a derived class.

            // overriding vs overloading
            //overriding is when a derived class provides a specific implementation of a method that is already defined in its base class,
            //while overloading is when a class has multiple methods with the same name but different parameters.

            // What keywords are used for Method Overriding? What does each one mean 
            // the keywords used for method overriding are "virtual" and "override".
            // "virtual" is used in the base class to indicate that a method can be overridden in a derived class,
            // while "override" is used in the derived class to indicate that a method is overriding a virtual method in the base class.

            #endregion

            #region Part 2
            Console.WriteLine("======== Cinema Opened ==========");
            Cinema cinema = new Cinema("Galaxy", false);
            cinema.OpenProjector();
            Console.WriteLine("Projector Started.");
            Console.WriteLine();
            StandardTicket standardTicket = new StandardTicket("Inception", 100.0, "A001");
            VIPTicket vipTicket = new VIPTicket("Interstellar", 200.0, true);
            IMAXTicket imaxTicket = new IMAXTicket("Avatar", 300.0, true);

            cinema.AddTicket(standardTicket);
            cinema.AddTicket(vipTicket);
            cinema.AddTicket(imaxTicket);
            Console.WriteLine("======== Set Price Test ==========");

            standardTicket.SetPrice(150.0);
            Console.WriteLine($"Setting Price directly: {standardTicket.Price}");

            standardTicket.SetPrice(100,1.5);
            Console.WriteLine($"Setting Price with multiplier: {standardTicket.Price}");

            Console.WriteLine("======== All Tickets ==========");
            cinema.PrintAllTickets();

            Console.WriteLine("======== Process single ticket ==========");
            cinema.ProcessTicket(standardTicket);
            #endregion
        }
    }
}
