using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Point_LineSegment
{
    internal class Point
    {
        private string name;
        private int x;
        private int y;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int X
        {
            get { return x; }
            set { x = value; }
        }
        public int Y
        {
            get { return y; }
            set { y = value; }
        }
        /*
        public Point ()
        {
            Console.WriteLine("(x;y): ");
            this.x = int.Parse(Console.ReadLine());
            this.y = int.Parse(Console.ReadLine());
        }*/
        public Point(string name, int x, int y)
        {
            this.Name = name;
            this.X = x;
            this.Y = y;
        }

    }
}