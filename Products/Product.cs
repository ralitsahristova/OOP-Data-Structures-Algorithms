using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Products
{
    internal class Product
    {
        public string name;
        public double price;
        public int broi;

        public Product(string name, double type, int broi)
        {
            this.name = name;
            this.price = price;
            this.broi = broi;
        }

        public override string ToString()
        {
            return $"Product: {name} \nPrice: {price} \nQuantity: {broi}\n" ;
        }
    }
}
