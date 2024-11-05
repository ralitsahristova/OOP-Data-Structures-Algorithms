using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkerSalary
{
    internal class Worker
    {
        private string name;
        private decimal baseSalary;
        private int years;

        public Worker()
        {

        }
        public Worker(string name, decimal baseSalary, int years)
        {
            this.name = name;
            this.baseSalary = baseSalary;
            this.years = years;
        }

        public string Name
        {
            get { return this.name; }
            set { this.name = value; }
        }

        public decimal BaseSalary
        {
            get { return this.baseSalary; }
            set { this.baseSalary = value; }
        }

        public int Years
        {
            get { return this.years; }
            set { this.years = value; }
        }
        public decimal CalculateSalary()
        {
            decimal sumYears = baseSalary * years / 100;
            decimal insuranceAmount = baseSalary + sumYears;
            decimal PercentSocialSecurity = 13.78m;
            decimal deductions = insuranceAmount * PercentSocialSecurity / 100;
            decimal totalSalary = insuranceAmount - deductions;
            return totalSalary;
        }
        public override string ToString()
        {
            return $"{name} - {CalculateSalary():F2} лв.";
        }
    }
}
