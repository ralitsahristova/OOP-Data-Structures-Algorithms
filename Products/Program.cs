using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Products
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product a = new Product("Bread", 1.5, 9);
            Product b = new Product("Chesse", 2, 16);
            Product c = new Product("Butter", 4, 5);

            /*
            a.name = Console.ReadLine();
            a.price = double.Parse(Console.ReadLine());
            a.broi = int.Parse(Console.ReadLine());
            */
            if(a.broi < 10) Console.WriteLine(a.ToString());
            if(b.broi < 10) Console.WriteLine(b.ToString());
            if(c.broi < 10) Console.WriteLine(c.ToString());
        }
    }

}
