using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment_3
{
    internal class Ticket
    {
        protected readonly int _ticketId;
        protected double _price;
        protected string _movieName;

        public double Price
        {
            get => _price;
            set
            {
                if (value > 0)
                    _price = value;
            }
        }

        public string MovieName { get; set; }
        public Ticket(string name, double price)
        {
            _ticketId++;
            _movieName = name;
            _price = price;
        }

        public double PriceAfterTax
        {
            get => _price * 1.14;
        }
        virtual public void PrintTicket()
        {
            Console.WriteLine($"Ticket ID: {_ticketId} | Movie Name: {_movieName} | Price: {_price} | Price After Tax: {PriceAfterTax}\n");
        }

        public void SetPrice(double price)
        {
            if (price > 0)
                _price = price;
        }

        public void SetPrice(double basePrice, double multiplier)
        {
            if (basePrice > 0 && multiplier > 0)
                _price = basePrice * multiplier;
        }
        public override string ToString()
        {
            return $"Ticket ID: {_ticketId} | Movie Name: {_movieName} | Price: {_price} | Price After Tax: {PriceAfterTax}\n";
        }

        public int GetTotalTickets()
        {
            return _ticketId;
        }
    }
}
