using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment_3
{
    internal class StandardTicket : Ticket
    {
        private string _seatNumber;
        public string SeatNumber { get; set; }
        public StandardTicket(string name, double price, string seatNumber) : base(name, price)
        {
            _seatNumber = seatNumber;
        }

        public override string ToString()
        {
            return $"Standard | {base.ToString()}Seat Number: {_seatNumber}\n";
        }

        public override void PrintTicket()
        {
            Console.WriteLine($"Standard |Ticket ID: {_ticketId} | Movie Name: {_movieName} | Price: {_price} | Price After Tax: {PriceAfterTax} | Seat Number: {_seatNumber}\n");
        }

    }

}
