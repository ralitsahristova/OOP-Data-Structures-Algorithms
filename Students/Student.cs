using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Students
{
    internal class Student
    {
        private string name;
        private string surname;
        private int class1;
        private double grades;
        private int excused_absences;
        private int unexcused_absences;

        public Student(string name, string surname)
        {
        }
        
        public Student(string name, string surname, int class1, int grades, int excused_absence, int unexcused_absences)
        {
            this.name = name;
            this.surname = surname;
            this.class1 = class1;
            this.grades = grades;
            this.excused_absences = excused_absence;
            this.unexcused_absences = unexcused_absences;
        }  

        public string Name
        {
            get { return this.name; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Невалиден низ");
                }
                this.name = value;
            }
        }

        public string Surname
        {
            get { return this.name; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Невалиден низ");
                }
                this.surname = value;
            }
        }

        public int Class
        {
            get { return this.class1; }
            set
            {
                if (value != null)
                {
                    throw new ArgumentException("Невалиден низ");
                }
                this.class1 = value;
            }
        }

        public double Grades
        {
            get { return this.grades; }
            set
            {
                if (value <= 2 || value >= 6)
                {
                    throw new ArgumentException("Невалиден низ");
                }
                this.grades = value;
            }
        }

        public int ExcusedAbsences
        {
            get { return this.excused_absences; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Невалиден низ");
                }
                this.excused_absences = value;
            }
        }
        public int UnexcusedAbsences
        {
            get { return this.unexcused_absences; }
            set
            {
                if (value >= 0)
                {
                    throw new ArgumentException("Невалиден низ");
                }
                this.unexcused_absences = value;
            }
        }




        public override string ToString()
        {
            return $"{name} {surname}\nКлас:{class1}\nУспех:{grades}\n{excused_absences} извинени отцъствия\n{unexcused_absences} неизвинени отцъствия\n";
        }
    }
}
