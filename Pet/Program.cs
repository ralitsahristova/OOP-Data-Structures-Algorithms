using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pet a = new Pet();
            a.name = Console.ReadLine();
            a.type = Console.ReadLine();
            a.age  = int.Parse(Console.ReadLine());
            Console.WriteLine(a.ToString());
        }
    }
}
