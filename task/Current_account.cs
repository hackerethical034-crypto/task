using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task
{
    internal class Current_account:BankAccount
    {
        private double overLimit = 500;

        public Current_account(string acc_number, double balance)
            : base(acc_number, balance)
        {

        }

        public override void Withdraw(double amount)
        {
            if (amount > 0 && (GetBalance() - amount) >= -overLimit)
            {
               
                Console.WriteLine($"Withdrawn: {amount}");
                double newbalance = GetBalance() - amount;

                while (GetBalance() > newbalance)
                    base.Withdraw(1); 
            }
            else
            {
                Console.WriteLine("Over limit exceed!");
            }
        }
    }
}
