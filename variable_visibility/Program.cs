namespace variable_visibility
{
    internal class Program
    {
        static int a = 1, b = 2, c = 5;
        static void Main(string[] args)
        {
            a = 3; b = 4;
            Console.WriteLine($"{a} {b} {c}");
            {
                int c = 50;
                Console.WriteLine($"{a} {b} {c}");
            }
            MethodOne();
            Console.WriteLine($"{a} {b} {c}");
            MethodTwo(c);
            Console.WriteLine($"{a} {b} {c}");
            MethodThree(ref c);
            Console.WriteLine($"{a} {b} {c}");
        }
        static void MethodOne()
        {
            a = 30;
            b = 40;
            Console.WriteLine($"{a} {b} {c}");
        }
        static void MethodTwo(int c)
        {
            c = a + b;
            Console.WriteLine($"{a} {b} {c}");
        }
        static void MethodThree(ref int c)
        {
            c = a * b;
            Console.WriteLine($"{a} {b} {c}");
        }
    }
}