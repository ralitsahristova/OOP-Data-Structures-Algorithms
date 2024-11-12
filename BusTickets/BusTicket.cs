using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BusTickets
{
    internal class BusTicket
    {

        public string From { get; set; }
        public string To { get; set; }
        public decimal Price { get; set; }
        public string ClientName { get; set; }

        private static int count = 0;
        private static decimal sum = 0;
        public BusTicket(string from, string to, decimal price, string clientName)
        {
            From = from;
            To = to;
            Price = price;
            ClientName = clientName;
            count++;
            sum += price;
        }


        public static int Count { get { return count; } }
        public static decimal Sum { get { return sum; } }
    }
}
