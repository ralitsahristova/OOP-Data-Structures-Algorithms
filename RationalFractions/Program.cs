using System.Numerics;
using static System.Reflection.Metadata.BlobBuilder;

namespace RationalFractions
{

    internal class Program
    {
        static void Main(string[] args)
        {
            //ctrl+F5 start
            Console.WriteLine("Vuvedi purva drob:");
            int ch1 = int.Parse(Console.ReadLine());
            int z1 = int.Parse(Console.ReadLine());
            Drobs drob1 = new Drobs(ch1, z1);
            Console.WriteLine(drob1.ToString());

            Console.WriteLine("Vuvedi vtora drob:");
            int ch2 = int.Parse(Console.ReadLine());
            int z2 = int.Parse(Console.ReadLine());
            Drobs drob2 = new Drobs(ch2, z2);
            Console.WriteLine(drob2.ToString());

            Drobs drob = new Drobs();

            drob.Sum(drob1, drob2);
            drob.Sukr(drob);
            Console.WriteLine("Subirane: " + drob.ToString());

            drob.Izv(drob1, drob2);
            drob.Sukr(drob);
            Console.WriteLine("Izvajdane: " + drob.ToString());

            drob.Umn(drob1, drob2);
            drob.Sukr(drob);
            Console.WriteLine("Umnojenie: " + drob.ToString());

            drob.Del(drob1, drob2);
            drob.Sukr(drob);
            Console.WriteLine("Delenie: " + drob.ToString());
        }
    }
}