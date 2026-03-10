using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment_3
{
    internal class Cinema
    {
        public string CinemaName { get; set; }
        public bool Projector { get; set; }

        private Ticket[] _tickets = new Ticket[20];

        public Ticket this[int index]
        {
            get => _tickets[index];
            set => _tickets[index] = value;
        }
        public Cinema(string name, bool projector)
        {
            CinemaName = name;
            Projector = projector;
        }

        public bool AddTicket(Ticket ticket)
        {
            for (int i = 0; i < 20; i++)
            {
                if (_tickets[i] == null)
                {
                    _tickets[i] = ticket;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllTickets()
        {
            Console.WriteLine($"Cinema: {CinemaName} | Projector: {(Projector ? "Opened" : "Closed")}\n");
            for (int i = 0; i < 20; i++)
            {
                Ticket? ticket = _tickets[i];
                if (ticket != null)
                {
                    Console.Write($"Ticket #{i+1} | ");
                    ticket.PrintTicket();
                }
            }
        }

        public void OpenProjector()
        {
            Projector = true;
        }
        public void CloseProjector()
        {
            Projector = false;
        }

        public void ProcessTicket(Ticket ticket)
        {
            ticket.PrintTicket();
        }
    }
}
