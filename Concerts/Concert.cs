using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Concerts
{
    internal class Concert
    {
        private string artist;
        private string city;
        private string place;
        private int date;
        private int hour;
        private int broi;
        private double price;

        public string Artist
        {
            get { return this.artist; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Невалиден низ");
                }
            }
        }

        public string City
        {
            get { return this.city; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Невалиден низ");
                }
            }
        }

        public string Place
        {
            get { return this.city; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Невалиден низ");
                }
            }
        }

        public int Date
        {
            get { return this.date; }
            set { this.date = value; }
        }

        public int Hour
        {
            get { return this.hour; }
            set { this.hour = value; }
        }

        public int Broi
        {
            get { return this.broi; }
            set { this.broi = value; }
        }

        public double Price
        {
            get { return this.price; }
            set { this.price = value; }
        }

        public Concert()
        {
            this.artist = Console.ReadLine();
            this.city = Console.ReadLine();
            this.place = Console.ReadLine();
            this.date = int.Parse(Console.ReadLine());
            this.hour = int.Parse(Console.ReadLine());
            this.broi = int.Parse(Console.ReadLine());
            this.price = double.Parse(Console.ReadLine());
        }

        /*
        public Concert(string artist, string city, string place, int date, int hour, int broi, double price, string artist, string city, string place, int date, int hour, int broi, double price)
        {
            this.Artist = artist;
            this.City = city;
            this.Place = place;
            this.Date = date;
            this.Hour = hour;
            this.Broi = broi;
            this.Price = price;
        }*/

        public double TotalSum()
        {
            double sum = this.Broi * this.Price;
            return sum;
        }

        public override string ToString()
        {
            return $"Artist: {this.Artist}\nCity: {this.City}\nPlace: {this.Place}\nDate: {this.Date}\nHour: {this.Hour}\nBroi: {this.Broi}\nPrice: {this.Price}";
        }
    }
}
