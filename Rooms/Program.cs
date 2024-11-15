namespace Rooms
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Room room1 = new Room("101", "cтандартна", 4, 100);
            Room room2 = new Room("102", "cтандартна", 5, 200);
            room1.Reservation("ivan", "fam", 2);
            room2.Reservation("ime", "dfam", 4);
            Console.WriteLine(room1.ToString());
            Console.WriteLine(room2.ToString());
        }
    }
}