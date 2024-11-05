namespace WorkerSalary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Name = ");
            string name = Console.ReadLine();
            Console.Write("BaseSalary = ");
            decimal baseSalary  = decimal.Parse(Console.ReadLine());
            Console.Write("Years = ");
            int years = int.Parse(Console.ReadLine());

            Worker a = new Worker(name, baseSalary, years);
            Console.WriteLine(a.ToString());
        }
    }
}