using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using atm.models;

namespace atm.services
{
    public class ATMService
    {
        public static void StartATM(User user)
        {
            Console.WriteLine($"\nWelcome, {user.FirstName} {user.LastName}!\n");

            bool running = true;

            while (running)
            {
                Console.WriteLine("\nSelect an operation:");
                Console.WriteLine("1. Check Balance");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. View Logs");
                Console.WriteLine("5. Exit");

                int choice = InputAnalyzer.ReadMenuOption("Enter your choice (1-5): ", 1, 5);

                if (choice == -1 || choice == 5)
                {
                    Console.WriteLine("Exiting ATM. Goodbye!");
                    break;
                }

                OperationType operation = (OperationType)choice;

                switch (operation)
                {
                    case OperationType.CheckBalance:
                        CheckBalance(user);
                        break;
                    case OperationType.Deposit:
                        Deposit(user);
                        break;
                    case OperationType.Withdraw:
                        Withdraw(user);
                        break;
                    case OperationType.ViewLogs:
                        ViewLogs(user);
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }

                if (!InputAnalyzer.ReadYesNoOrNumber("Do you want to perform another operation? (1 = Yes, 2 = No, or type yes/no): "))
                {
                    running = false;
                }
            }
        }
        private static void CheckBalance(User user)
        {
            Console.WriteLine($"\nYour current balance is: {user.Balance} GEL");
            LoggingService.addLog(user, OperationType.CheckBalance, "Checked balance.");
        }

        private static void Deposit(User user)
        {
            decimal amount = InputAnalyzer.ReadDecimal("Enter amount to deposit: ");
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be positive!");
                return;
            }

            user.Balance += amount;
            DataServices.UpdateUser(user);
            Console.WriteLine($"Deposited {amount} GEL. New balance: {user.Balance} GEL");
            LoggingService.addLog(user, OperationType.Deposit, $"Deposited {amount} GEL.");
        }

        private static void Withdraw(User user)
        {
            decimal amount = InputAnalyzer.ReadDecimal("Enter amount to withdraw: ");
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be positive!");
                return;
            }

            if (amount > user.Balance)
            {
                Console.WriteLine("Insufficient funds!");
                return;
            }

            user.Balance -= amount;
            DataServices.UpdateUser(user);
            Console.WriteLine($"Withdrew {amount} GEL. New balance: {user.Balance} GEL");
            LoggingService.addLog(user, OperationType.Withdraw, $"Withdrew {amount} GEL.");
        }

        private static void ViewLogs(User user)
        {
            List<LogOperation> logs = DataServices.LoadLogs();

            var userLogs = logs.Where(log => log.Message.Contains($"id: {user.Id}")).ToList();

            if (userLogs.Count == 0)
            {
                Console.WriteLine("No operations logged yet.");
                return;
            }

            Console.WriteLine("\nOperation Logs:");
            foreach (var log in userLogs)
            {
                Console.WriteLine($"{log.Timestamp}: {log.Message}");
            }
        }
    }
}