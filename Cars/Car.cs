using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cars
{
    internal class Car
    {
        public string brand;
        public string model;
        public int year;
        public double price;

        public Car(string brand, string model, int year, double price)
        {
            this.brand = brand;
            this.model = model;
            this.year = year;
            this.price = price;
        }


        public override string ToString()
        {
            return $"Brand: {this.brand} \nModel: {this.model}\nYear of manufacture: {this.year} \nPrice: {this.price}\n";
        }
    }
}
