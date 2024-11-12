using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMathCalcs
{
    internal class MyMathCalc
    { 
        public static int Min(int a, int b)
        { return (a < b) ? a : b; }

        public static int Pow(int a, int n)
        {
            int P = 1;
            for (int i = 1; i <= n; i++)
                P = P * a;
            return P;
        }
    }
}
