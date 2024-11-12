using System.Drawing;

namespace BusTickets
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BusTicket ticket1 = new BusTicket("Sofia", "Varna", 25, "Anna");
            BusTicket ticket2 = new BusTicket("Veliko Tarnovo", "Burgas", 19, "Anna"); 
            Console.WriteLine($"Total bus tickets: {BusTicket.Count}");
            Console.WriteLine($"Total price: {BusTicket.Sum}");
        }
    }
}