using System;

namespace BankAccountSimulator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.Write("Enter initial balance: ");
            decimal balance = Convert.ToDecimal(Console.ReadLine());

            BankAcc account = new BankAcc(name, balance);

            while (true)
            {
                Console.WriteLine("\n1. Deposit\n2. Withdraw\n3. Check Balance\n4. Exit");
                Console.Write("Choose (1,2,3,4): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter amount to deposit: ");
                        decimal dep = Convert.ToDecimal(Console.ReadLine());
                        account.Deposit(dep);
                        break;
                    case "2":
                        Console.Write("Enter amount to withdraw: ");
                        decimal wd = Convert.ToDecimal(Console.ReadLine());
                        account.Withdraw(wd);
                        break;
                    case "3":
                        account.ShowBalance();
                        break;
                    case "4":
                        Console.WriteLine("Exited");
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}