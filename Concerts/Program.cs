using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Concerts
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Concert a = new Concert();
            Console.WriteLine(a.TotalSum() + "\n");
            Console.WriteLine(a.ToString());
        }
    }
}
