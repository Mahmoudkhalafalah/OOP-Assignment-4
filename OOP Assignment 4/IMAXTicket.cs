using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment_3
{
    internal class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }


        public IMAXTicket(string name, double price, bool is3D) : base(name, price)
        {
            Is3D = is3D;
            if (is3D)
                this.Price = price + 30;
        }
        public override string ToString()
        {
            return $"IMAX | {base.ToString()}3D: {(Is3D ? "Yes" : "No")}\n";
        }

        public override void PrintTicket()
        {
            Console.WriteLine($"Ticket ID: {_ticketId} | Movie Name: {_movieName} | Price: {_price} | Price After Tax: {PriceAfterTax} | 3D: {(Is3D ? "Yes" : "No")}\n");
        }
    }

}
