using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Point_LineSegment
{
    internal class Program
    {
        static void Main(string[] args)
        {/*
            Console.WriteLine("A(x;y): ");
            int aX = int.Parse(Console.ReadLine());
            int aY = int.Parse(Console.ReadLine());

            Console.WriteLine("B(x;y): ");
            int bX = int.Parse(Console.ReadLine());
            int bY = int.Parse(Console.ReadLine());
            */
            Point a = new Point("ime1", 6, 5);
            Point b = new Point("ime2", 1, 5);
            LineSegment x = new LineSegment(a, b);

            //Console.WriteLine(a.X);
            //Console.WriteLine(a.Y);

            //Console.WriteLine(x.A);
            x.ToString();
        }
    }
}
