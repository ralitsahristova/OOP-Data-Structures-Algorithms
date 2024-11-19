using System.ComponentModel;

namespace Days_of_week
{

    internal class Program
    {
        enum Months { January = 1, February, March, April, May, June, July, August, September, October, November, December}
        enum DayOfWeek { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }
        enum Seasons { Spring = 1, Summer = 2, Autumn = 3, Winter = 4 }
        enum Colors { Red = 'R', Green = 'G', Blue = 'B' }
        enum Directions { Left, Right, Forward, Back };

        /*
        public static void GoTo(Directions direction)
        {
            switch (direction)
            {
                case Directions.Back:
                    Console.WriteLine("Go back");
                    break;
                case Directions.Forward:
                    Console.WriteLine("Go forward");
                    break;
                case Directions.Left:
                    Console.WriteLine("Turn left");
                    break;
                case Directions.Right:
                    Console.WriteLine("Turn right ");
                    break;
            }
        }*/

        static void Main(string[] args)
        {



            Console.WriteLine($"Today is {DayOfWeek.Monday}.");
            Console.WriteLine($"Hello, {Seasons.Summer}!");
            Console.WriteLine($"{(int)Seasons.Summer}");
            Console.WriteLine($"{(char)Colors.Red}");
            Console.WriteLine($"It's {Months.October}");

            Console.WriteLine($"-----------------------------------------");
            foreach (Months d in Enum.GetValues(typeof(Months))) Console.WriteLine($"{(int)d}-{d}");
            Console.WriteLine($"-----------------------------------------");

            DayOfWeek today = DayOfWeek.Monday;
            Console.WriteLine(today); // Output: Monday
            int dayNumber = (int)today; // dayNumber = 0
            DayOfWeek anotherDay = (DayOfWeek)2; // anotherDay = Wednesday
            if (today == DayOfWeek.Monday)
            {
                Console.WriteLine("It's the beginning of the week!");
            }
            Console.WriteLine($"-----------------------------------------");
            /*
            Directions direction = Directions.Forward;
            GoTo(direction); // "Go forward"
            Console.ReadKey();*/

        }
    }
}