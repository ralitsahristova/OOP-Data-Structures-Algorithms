namespace static_members_class
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Point A = new Point(2, 4);
            Point B = new Point(2, 3);
            Console.WriteLine(Point.Count);
        }
    }
}