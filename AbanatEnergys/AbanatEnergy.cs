using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace AbanatEnergys
{
    internal class AbanatEnergy
    {
        private string name;
        private string surname;
        private int day_energy;
        private int night_energy;

        public string Name
        { 
            set
            {
                if (value.Length < 3)
                {
                    throw new ArgumentException("Невалиден низ");
                }
            }
            get { return name; } 
        }

        public string Surname
        {
            set
            {
                if (value.Length < 3)
                {
                    throw new ArgumentException("Невалиден низ");
                }
            }
            get { return surname; }
        }

        public int DayEnergy
        {
            set
            {
                if(value < 0)
                {
                    throw new ArgumentException("Невалиден низ");
                }
            }
            get { return day_energy; } 
        }
        public int NightEnergy
        {
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Невалиден низ");
                }
            }
            get { return night_energy; }
        }

        public AbanatEnergy(string name, string surname, int day_energy, int night_energy)
        {
            this.name = name;
            this.surname = surname;
            this.day_energy = day_energy;
            this.night_energy = night_energy;
        }

        public double Formula()
        {
            return DayEnergy * 0.24 + NightEnergy * 0.14;
        }

        public override string ToString()
        {
            return $"{Name,-10}|{Surname,-10}|{DayEnergy,-10}|{NightEnergy,-10}|{Formula():F2}";
        }

        public bool Check()
        {
            if (this.Formula() > 100) return true;
            else return false;
        }
        public string Print()
        {
            if (Check()) { return this.ToString(); }
            else return "";
        }

    }
}
