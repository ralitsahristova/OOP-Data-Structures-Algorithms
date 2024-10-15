using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employees
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee a = new Employee();
            Employee b = new Employee("Ime1", "Adele", 89987687, "wadad", 2005, 21123);
            Console.WriteLine(a.ToString());
        }
    }
}
