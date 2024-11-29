using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointLineSegment
{
    internal class LineSegment
    {

        public Point A;
        public Point B;
        public string Name
        {
            get { return A.Name + B.Name; }
        }

        public LineSegment(Point a, Point b)
        {
            this.A = a;
            this.B = b;
        }

        public double Size()
        {
            double d = Math.Sqrt(((B.X - A.X) * (B.X - A.X)) + ((B.Y - A.Y) * (B.Y - A.Y)));
            return d;
        }

        public override string ToString()
        {
            return $"{this.Name}\nd = {this.Size()};";
        }
    }
}
