using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task
{
    internal class BankAccount
    {
        private string acc_number;
        private double balance;

        public BankAccount(string acc_number, double init_balance)
        {
           this.acc_number = acc_number;
            balance= init_balance ;
        }
        public string GetAccountNumber()
        {
            return acc_number;
        }

        public double GetBalance()
        {
            return balance;
        }
        public void Deposite(double amount )
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposited: {amount}");
            }
            else
            {
                Console.WriteLine("Invalid deposit amount!");
            }


        }
        public virtual void Withdraw(double amount)
        {
            if (amount <= balance && amount > 0)
            {
                balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}");
            }
            else
            {
                Console.WriteLine("Insufficient balance or invalid amount!");
            }
        }
    }
}
