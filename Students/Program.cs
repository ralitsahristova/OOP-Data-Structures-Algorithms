namespace Students
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student a = new Student("Margo","Atanasova", 10, 5, 20, 45);
            Console.WriteLine(a.ToString());
        }
    }
}