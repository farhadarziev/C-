
using System;
using System.IO;

namespace BankAccountSimulator
{
    public class BankAcc
    {
        private string owner;
        private decimal balance;
        private string logFile = "history.txt";

        public BankAcc(string owner, decimal initialBalance)
        {
            this.owner = owner;
            this.balance = initialBalance;
            Log("Bank account created for " + owner + ", initial balance " + balance);
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be positive.");
                return;
            }

            balance += amount;
            Console.WriteLine($"Deposited: " + amount);
            Log("Deposited " + amount + ". Balance: " + balance);
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdraw amount must be positive.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Insufficient funds.");
                Log("Failed withdrawal of "+ amount + ". Balance: " + balance);
                return;
            }

            balance -= amount;
            Console.WriteLine($"Withdrawn: " + amount);
            Log($"Withdrawn " + amount + ". Balance: " + balance);
        }

        public void ShowBalance()
        {
            Console.WriteLine($"Current balance: "+ balance);
            Log($"Checked balance: " + balance);
        }

        private void Log(string message)
        {
            try
            {
                string projectDir = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;
                string path = Path.Combine(projectDir, logFile);
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
                File.AppendAllText(path, logEntry + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error writing to log file: " + ex.Message);
            }
        }



    }
}
