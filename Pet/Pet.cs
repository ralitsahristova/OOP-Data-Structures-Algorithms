using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pet
{
    internal class Pet
    {
        public string name;
        public string type;
        public int age;
        /*
        public Pet(string name, string type, int age)
        {
            this.name = name;
            this.type = type;
            this.age = age;
        }*/

        public override string ToString()
        {
            return $"this is {this.name}, the {this.type}, who is {this.age} years old";
        }
    }
}
