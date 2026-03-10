using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment_3
{
    internal class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public double ServiceFees { get; set; }
        public VIPTicket(string name, double price, bool loungeAccess) : base(name, price)
        {
            LoungeAccess = loungeAccess;
            ServiceFees = 50;
        }

        public override string ToString()
        {
            return $"VIP | {base.ToString()}Lounge Access: {(LoungeAccess ? "Yes" : "No")} | Service Fees: {ServiceFees}\n";
        }

        public override void PrintTicket()
        {
            Console.WriteLine($"Ticket ID: {_ticketId} | Movie Name: {_movieName} | Price: {_price} | Price After Tax: {PriceAfterTax} | Lounge Access: {(LoungeAccess ? "Yes" : "No")} | Service Fees: {ServiceFees}\n");
        }
    }
}
