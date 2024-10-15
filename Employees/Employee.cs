using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Employees
{
    internal class Employee
    {
        private string name;
        private string surname;
        private int egn;
        private string position;
        private int employment_year;
        private int salary;


        public string Name
        {
            get { return this.name; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Невалиден низ");
                }
            }
        }

        public string Surname
        {
            get { return this.surname; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Невалиден низ");
                }
            }
        }

        public int EGN
        {
            get { return this.egn; }
            set
            {/*
                if (value != null && value != 0)
                {
                    throw new ArgumentException("Невалиден низ");
                }*/
            }
        }

        public string Position
        {
            get { return this.position; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Невалиден низ");
                }
            }
        }


        public int Salary
        {
            get { return this.salary; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Невалиден низ");
                }
            }
        }

        public int Employment_year
        {
            get { return this.employment_year; }
            set { }
        }

        public Employee()
        {
            this.name = Console.ReadLine();
            this.surname = Console.ReadLine();
            this.egn = int.Parse(Console.ReadLine());
            this.position = Console.ReadLine();
            this.employment_year = int.Parse(Console.ReadLine());
            this.salary = int.Parse(Console.ReadLine());
        }

        public Employee(string name, string surname, int egn, string postion, int employment_year, int salary)
        {
            this.Name = name;
            this.Surname = surname;
            this.EGN = egn;
            this.Position = postion;
            this.Employment_year = employment_year;
            this.Salary = salary;
        }

        public override string ToString()
        {
            return $"Name: {this.Name}, Surname: {this.Surname}, EGN: {this.EGN}, Position: {this.Position}, Employment year: {this.Employment_year}, Salary: {this.Salary}";
        }

    }
}
