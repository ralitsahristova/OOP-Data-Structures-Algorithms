namespace PointLineSegment
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Point a = new Point("ime1", 6, 5);
            Point b = new Point("ime2", 1, 5);
            LineSegment x = new LineSegment(a, b);

            Console.WriteLine($"{a.Name}(x;y): {a.X}:{a.Y}");
            Console.WriteLine($"{b.Name}(x;y): {b.X}:{b.Y}");
            Console.WriteLine();
            Console.WriteLine(x.ToString());
        }
    }
}