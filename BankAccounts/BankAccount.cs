using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccounts
{
    internal class BankAccount
    {
        private string name;
        private string surname;
        private decimal sum;
        private string account;

        public BankAccount()
        {
           
        }

        public BankAccount(string name, string surname, string account, decimal sum)
        {
            Name = name;
            Surname = surname;
            Sum = sum;
            Account = account;
        }

        public void A(decimal n_sum)
        {
           this.Sum = this.Sum - n_sum;

        }

        public string Account
        {
            get { return this.account; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Невалиден низ");
                }
                this.account = value;
            }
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

        public decimal Sum
        {
            get { return this.sum; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Невалиден низ");
                }
                this.sum = value;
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
                this.surname = value;
            }
        }

        public override string ToString()
        {
            return $"{Name} {Surname} - {Sum:F2}лв.";
        }
    }
}
