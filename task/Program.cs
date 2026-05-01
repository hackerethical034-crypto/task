using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task
{
    internal class Program
    {
        static void Main(string[] args)
        {
        
                BankAccount acc1 = new Savingaccount("SA123", 1000);
                BankAccount acc2 = new Current_account("CA456", 1000);

                Console.WriteLine("=== Savings Account ===");
                acc1.Withdraw(1200); 

                Console.WriteLine("\n=== Current Account ===");
                acc2.Withdraw(1200);

                Console.WriteLine("\n=== Deposit Test ===");
                acc1.Deposite(500);
            }
        }
    
}
