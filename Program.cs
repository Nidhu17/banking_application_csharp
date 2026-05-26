using System;
using System.Collections.Generic;
using System.Transactions;

namespace Bank_Aplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Amana Bank");
            Console.WriteLine("=====================");
            Console.WriteLine("welcome to Amana Bank");
            Console.WriteLine("=====================");

            Console.WriteLine("==================================================");
            Console.WriteLine("1.Deposit\n2.Withdraw\n3.Check Balance\n4.Exit");
            Console.WriteLine("==================================================");

            string Bankname = "Amana Bank";
            Console.WriteLine(Bankname);

            string AccountHolderName = "V.Sivakumar";
            Console.WriteLine("AccountHolder: " + AccountHolderName);

            long AcountNumber = 85205742057;
            Console.WriteLine("AcountNumber: " + AcountNumber);

            decimal Balance = 1000.00m;
            Console.WriteLine("Available Balance: " + Balance);


            Console.Write("Enter AccountHolder Name: ");
            AccountHolderName = Console.ReadLine() ?? "";

            Console.WriteLine($"hello,{AccountHolderName}!");

            Console.Write("Enter Your Opening Balance: ");
            decimal OpeningBalance = Convert.ToDecimal(Console.ReadLine());

            Balance = OpeningBalance;

            Console.WriteLine($"Opening Balance:{OpeningBalance:C}");
            List<string> transactionHistory = new List<string>();
            bool running = true;
            while(running){
                Console.Clear();
                Console.WriteLine("Bank Menu");
                Console.WriteLine("01.View Account");
                Console.WriteLine("02.View Balance");
                Console.WriteLine("03.Deposit");
                Console.WriteLine("04.Withdraw");
                Console.WriteLine("05.Transaction History");
                Console.WriteLine("06.Exit");

                Console.Write("Enter Your Choice(1-6): ");
                int choice = int.Parse(Console.ReadLine()!);

                switch (choice)
                {
                    case 1:
                        Console.Clear();
                        Console.WriteLine("Account Details");
                        Console.WriteLine($"AccountHolderName: {AccountHolderName}");
                        Console.WriteLine($"AcountNumber: {AcountNumber}");
                        Console.WriteLine($"Balance: {Balance:C}");
                        break;

                    case 2:
                        Console.Clear();
                        Console.WriteLine($"Balance: {Balance:C}");
                        break;

                    case 3:
                        Console.Clear();
                        Console.Write("Enter the deposit amount: ");
                        decimal depositAmount = Convert.ToDecimal(Console.ReadLine());

                        if (depositAmount > 0)
                        {
                            Balance += depositAmount;
                            Console.WriteLine($"{depositAmount:C} deposited successfully!");
                            Console.WriteLine($"New Balance: {Balance:C}");

                            transactionHistory.Add($"Deposited: +{depositAmount:C} | New Balance: {Balance:C} |Time:{DateTime.Now}");

                        }
                        else
                        {
                            Console.WriteLine("Invalid amount!");
                        }
                        break;

                    case 4:
                        Console.Clear();
                        Console.Write("Enter the Withdrawal amount: ");
                        decimal withdrawAmount = Convert.ToDecimal(Console.ReadLine());
                         
                        if (withdrawAmount <= Balance && withdrawAmount > 0)
                        {
                            Balance -= withdrawAmount;
                            Console.WriteLine($"{withdrawAmount:C} withdrawn successfully!");
                            Console.WriteLine($"Remaining Balance: {Balance:C}");

                            transactionHistory.Add($"withdrawn: -{withdrawAmount:C}| New Balance:{Balance:C}| Time:{DateTime.Now}");
                        }
                        else
                        {
                            Console.WriteLine("Insufficient balance!");
                        }
                        break;

                    case 5:
                        Console.WriteLine("---Transaction History---");
                        if (transactionHistory.Count == 0)
                        {
                            Console.WriteLine("No transactions yet.");
                        }
                        else
                        {
                            foreach(string trans in transactionHistory){
                                Console.WriteLine(trans);
                            }
                        }
                        break;

                    case 6:
                                Console.WriteLine("Thank you for using Amana Bank!");
                                break;

                            default:
                                Console.WriteLine("Invalid Choice!");
                                break;



                            }
                if (running)
                {
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadKey();
                }
                
            }
                
            
        }

        static void ShowWelcomeMassage()
        {
            Console.WriteLine("=====================");
            Console.WriteLine("welcome to Amana Bank");
            Console.WriteLine("=====================");
        }

        static void ShowMenu()
        {
            Console.WriteLine("01.View Account");
            Console.WriteLine("02.View Balance");
            Console.WriteLine("03.Deposit");
            Console.WriteLine("04.Withdraw");
            Console.WriteLine("05.Exit");
        }

        static void ShowAccountDetails(string name, int accNo, decimal balance)
        {
            Console.WriteLine("AccountHolderName: " + name);
            Console.WriteLine("AcountNumber: " + accNo);
            Console.WriteLine("Balance: " + balance);
        }
    }

    public class BankAccount
    {
        public string AccountHolder { get; set; } = "";
        public int AccountNumber { get; set; }

        public decimal Balance { get; private set; }

        public List<string> Transactions { get; private set; } = new List<string>();

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;

                Transactions.Add($"Deposited: {amount} on {DateTime.Now}");

                Console.WriteLine("Deposit successful!");
            }
            else
            {
                Console.WriteLine("Invalid amount!");
            }
        }

        public bool Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;

                Transactions.Add($"Withdrawn: {amount} on {DateTime.Now}");

                Console.WriteLine("Withdrawal successful!");

                return true;
            }

            Console.WriteLine("Insufficient balance!");
            return false;
        }

        public void ShowTransactions()
        {
            if (Transactions.Count == 0)
            {
                Console.WriteLine("No transactions yet.");
                return;
            }

            foreach (var t in Transactions)
            {
                Console.WriteLine(t);
            }
        }
    }
}