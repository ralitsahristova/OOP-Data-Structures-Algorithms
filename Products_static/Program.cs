namespace Products_static
{
    internal class Program
    {

        static void Main(string[] args)
        {
            DateTime a = new DateTime(2011, 6, 10);
            Product product1 = new Product("Bread", "POAD", a, 25, 5, 2);

            DateTime b = new DateTime(2012, 7, 4);
            Product product2 = new Product("Butter", "POAD", b, 20, 2, 1);

            Console.WriteLine(product1.ToString());
            Console.WriteLine(product2.ToString());

            Console.WriteLine(product1.Count);
            Console.WriteLine(product1.Sum);
        }
    }
}