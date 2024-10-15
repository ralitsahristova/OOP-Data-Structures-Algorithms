using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrianglesFuull
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //string name=Console.ReadLine();
            //int a=int.Parse(Console.ReadLine());
            //int b=int.Parse(Console.ReadLine());
            //int c=int.Parse(Console.ReadLine());
            //Triangle triangle = new Triangle(name,a,b,c);

            Triangle triangle = new Triangle();
            Console.Write("Name: ");
            triangle.Name = Console.ReadLine();
        }
    }
}
