using System.Data;

namespace AbanatEnergys
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AbanatEnergy a = new AbanatEnergy("Mariq", "Georgieva", 150, 200);
            AbanatEnergy b = new AbanatEnergy("Stoqn", "Marinov", 121, 500);
            AbanatEnergy c = new AbanatEnergy("Anna", "Hristova", 679, 434);
            AbanatEnergy d = new AbanatEnergy("Alex", "Martinov", 134, 223);
            AbanatEnergy e = new AbanatEnergy("Kalina", "Grozdeva", 1056, 2100);

            Console.WriteLine(a.ToString());
            Console.WriteLine(b.ToString());
            Console.WriteLine(c.ToString());
            Console.WriteLine(d.ToString());
            Console.WriteLine(e.ToString());

            Console.WriteLine("---------------------------------------------------");

            if (a.Check()) Console.WriteLine(a.ToString());
            if (b.Check()) Console.WriteLine(b.ToString());
            if (c.Check()) Console.WriteLine(c.ToString());
            if (d.Check()) Console.WriteLine(d.ToString());
            3
            if (e.Check()) Console.WriteLine(e.ToString());
        }
    }
}