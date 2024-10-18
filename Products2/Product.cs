using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Products2
{
    internal class Product
    {
        private string name;
        private int broi;
        private double price;
        private string manufacturer;
        private int production_date;
        private int shelf_life;


        public string Name
        {
            get { return this.name; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Невалиден низ");
                }
            }
        }

        public int Broi
        {
            get { return this.broi; }
            set{ this.broi = value; }
        }


        public double Price
        {
            get { return this.price; }
            set { this.price = value; }
        }

        public string Manufacturer
        {
            get { return this.manufacturer; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Невалиден низ");
                }
            }
        }
        public int Production_date
        {
            get { return this.production_date; }
            set { this.production_date = value; }
        }

        public int Shelf_life
        {
            get { return this.shelf_life; }
            set { this.shelf_life = value; }
        }
        
        public Product()
        {
            this.name = Console.ReadLine();
            this.broi = int.Parse(Console.ReadLine());
            this.price = double.Parse(Console.ReadLine());
            this.manufacturer = Console.ReadLine();
            this.production_date = int.Parse(Console.ReadLine());
            this.shelf_life = int.Parse(Console.ReadLine());
        }

        public Product(string name, int broi, double price, string manufacturer, int production_date, int shelf_life)
        {
            this.Name = name;
            this.Broi = broi;
            this.Price = price;
            this.Manufacturer = manufacturer;
            this.Production_date = production_date;
            this.Shelf_life = shelf_life;
        }
        public override string ToString()
        {
            return $"Product: {this.Name}, Broi: {this.Broi}, Price: {this.Price}, Manufacturer: {this.Manufacturer}, Production_date: {this.Production_date}, Shelf_life: {this.Shelf_life}";
        }

    }

}
