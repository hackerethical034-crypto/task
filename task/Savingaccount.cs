using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task
{
    class Savingaccount : BankAccount
    {
        public Savingaccount(string acc_number, double balance)
       : base(acc_number, balance)
        {
        }

        public override void Withdraw(double amount)
        {
            if (amount <= GetBalance())
            {
                base.Withdraw(amount);
            }
            else
            {
                Console.WriteLine("Savings account cannot go below zero!");
            }
        }
    }
}
