using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrianglesFuull
{
    internal class Triangle
    {

        private string name;
        private double a;
        private double b;
        private double c;
        public string Name
        {
            get { return this.name; }
            set
            {
                if (value.Length != 3)
                { throw new ArgumentException("Невалидна стойност!"); }
                this.name = value;
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Невалиден низ");
                }
            }
        }

        public double A
        {
            get { return this.a; }
            set
            {
                if (value <= 0)
                { throw new ArgumentException("Невалидна стойност!"); }
                this.a = value;
            }
        }
        public double B
        {
            get { return this.b; }
            set
            {
                if (value <= 0)
                { throw new ArgumentException("Невалидна стойност!"); }
                this.b = value;
            }
        }
        public double C
        {
            get { return this.c; }
            set
            {
                if (value <= 0)
                { throw new ArgumentException("Невалидна стойност!"); }
                this.c = value;
            }
        }

        public Triangle(string name, double a, double b, double c)
        {
            this.Name = name;
            this.A = a;
            this.B = b;
            this.C = c;
        }

        public Triangle()
        {
            this.name = "";
            this.a = 0;
            this.b = 0;
            this.c = 0;
        }
    }
}
