using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Products_static
{
    internal class Product
    {
        public string Name { get; set; }
        public string Producer { get; set; }
        public DateTime Date { get; set; }
        public int Durability { get; set; }
        public int Broi { get; set; }
        public decimal Price { get; set; }
        private static int count = 0;
        private static decimal sum = 0;

        public Product(string name, string producer, DateTime date, int durability, int broi, decimal price)
        {
            Name = name;
            Producer = producer;
            Date = date;
            Durability = durability;
            Broi = broi;
            Price = price;
            count += broi;
            sum += (price * broi);
        }

        public override string ToString()
        {
            return $"Име на продукта: {Name}\nПроизводител: {Producer}\nДата на производство: {Date}\nТрайност(дни): {Durability}\nБрой: {Broi}\nЦена: {Price}";
        }

        public int Count { get { return count; } }
        public decimal Sum { get { return sum; } }
    }
}
