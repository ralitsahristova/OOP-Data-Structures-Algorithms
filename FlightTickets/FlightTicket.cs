using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightTickets
{
    internal class FlightTicket
    {
        const int max = 12;
        private int count = 0;

        public string Name { get; set; }
        public string Surname { get; set; }
        public string Place { get; set; }

        public FlightTicket(string name, string surname, string place)
        {
            this.Name = name;
            this.Surname = surname;
            this.Place = place;
            count++;
        }

        public static int Count { get { return count; } }

        public override string ToString() 
        {
            return $"{Name} {Surname} {Place}";
        }
    }
}
