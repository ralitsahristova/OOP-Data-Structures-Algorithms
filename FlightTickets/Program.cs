namespace FlightTickets
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FlightTicket a = new FlightTicket("Mariq", "Stefanova", "Burgas");
            FlightTicket b = new FlightTicket("Atanas", "Hristov", "Burgas");
            FlightTicket c = new FlightTicket("Pavel", "Marinov", "Burgas");
            FlightTicket d = new FlightTicket("Anna", "Koleva", "Burgas");



            Console.WriteLine("Hello, World!");
        }
    }
}