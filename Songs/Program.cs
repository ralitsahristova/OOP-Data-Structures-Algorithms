using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Songs
{
    internal class Program
    {

            static Song IsLongest(Song a, Song b, Song c)
            {
            Song max = a;
            if (b.time > max.time) max = b;
            if (c.time > max.time) max = c;
            return max;
            
        }

        static void Main(string[] args)
        {
            Song a = new Song("Ime1", "Adele", "pop", 125, 2005, "Album1");
            Song b = new Song("Ime2", "Beyonce", "rap", 130, 2002, "Album2");
            Song c = new Song("Ime3", "Ariana", "jass", 110, 2004, "Album3");


            Console.WriteLine(a.ToString());
            Console.WriteLine(b.ToString());
            Console.WriteLine(c.ToString());

            Console.WriteLine($"Longest song is: \n{IsLongest(a, b, c).ToString()}");
            Console.WriteLine($"Sum of {a.name},{b.name} and {c.name} time is: {a.time + b.time + c.time}\n");

            Song t = new Song(a);
            Console.WriteLine(t.ToString());


        }
    }
}
