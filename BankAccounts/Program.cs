using System.Runtime;

namespace BankAccounts
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount("Margo", "Atanasova", "margp_a", 200000);
            Console.WriteLine(account.ToString());
            decimal n = decimal.Parse(Console.ReadLine());
            account.A(n);
            Console.WriteLine(account.ToString());
        }
    }
}