using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cars
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Choose a brand: Opel BMW Audi");
            string brand = Console.ReadLine();

            Car a = new Car("BMW", "P", 2005, 4000);
            Car b = new Car("Opel", "Corsa", 2007, 5600);
            Car c = new Car("Opel", "Vera", 2002, 7200);

            /*
            a.brand = Console.ReadLine();
            a.model = Console.ReadLine();
            a.year = int.Parse(Console.ReadLine());
            a.price = double.Parse(Console.ReadLine());
            */

            if (a.brand == brand) Console.WriteLine(a.ToString());
            if (b.brand == brand) Console.WriteLine(b.ToString());
            if (c.brand == brand) Console.WriteLine(c.ToString());
        }
    }
}
