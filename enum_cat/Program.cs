using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnumCat
{
    enum Meal { fish = 1, mouse, chicken, beef, pork };
    class Program
    {
        class Cat
        {
            public int fillness;
            public void eat(Meal meal)
            {
                fillness += (int)meal;
            }
            public Cat(int fillness)
            {
                this.fillness = fillness;
            }
        }
        static void Main(string[] args)
        {
            Cat cat = new Cat(0);
            int b = 10;
            while (b > 5)
            {
                Console.WriteLine($"Cat fillness level is {cat.fillness}");
                int a = Convert.ToInt32(Console.ReadLine());
                switch (a)
                {

                    case (int)Meal.fish:
                        cat.eat(Meal.fish);
                        break;
                    case (int)Meal.mouse:
                        cat.eat(Meal.mouse);
                        break;
                    case (int)Meal.chicken:
                        cat.eat(Meal.chicken);
                        break;
                    case (int)Meal.pork:
                        cat.eat(Meal.pork);
                        break;
                    case (int)Meal.beef:
                        cat.eat(Meal.beef);
                        break;
                    case 0:
                        b = 1;
                        break;
                }
            }
        }
    }
}
