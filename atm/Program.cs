using atm.services;

namespace atm;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Welcome to the ATM service!");
        bool exitProgram = true;
        while (exitProgram)
        {
            Console.WriteLine("Please select an option");
            Console.WriteLine("1. Login");
            Console.WriteLine("2. Register");
            Console.WriteLine("3. Exit");

            int choice = InputAnalyzer.ReadMenuOption("Enter your choice (1-3): ", 1, 3);

            if (choice == -1 || choice == 3)
            {
                Console.WriteLine("Exiting application. Goodbye!");
                break;
            }

            switch (choice)
            {
                case 1:
                    var user = AuthService.Login();
                    if (user != null)
                    {
                        ATMService.StartATM(user);
                    }
                    break;
                case 2:
                    AuthService.Register();
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }
}