using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rooms
{
    internal class Room
    {
        private string number;
        private string type;
        private int broi;
        private double price;

        public string Number
        {
            get { return number; }
            set { number = value; }
        }

        public string Type
        {
            get { return type; }
            set { type = value; }
        }
        public int Broi
        {
            get { return broi; }
            set { broi = value; }
        }
        public double Price
        {
            get { return price; }
            set { price = value; }
        }


        public Room(string number, string type, int broi, double price)
        {
            this.number = number;
            this.type = type;
            this.broi = broi;
            this.price = price;
        }


        public string Reservation(string name, string surname, int days)
        {
            return $"{name} {surname} - {days} нощувки: {Price}лв.";
        }

        public override string ToString()
        {
            return $"Вашата стая е {number}/{type}/ с 2 легла, {Price:F2}лв. на вечер.";
        }

    }
}
