using System;
using System.Text.RegularExpressions;

namespace atm.services
{
    public static class InputAnalyzer
    {
        public static string ReadString(string prompt)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Input cannot be empty");

            return input.Trim();
        }

        public static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                string input = ReadString(prompt);

                if (IsExitCommand(input))
                    return -1m;

                if (!decimal.TryParse(input, out decimal amount) || amount <= 0)
                {
                    Console.WriteLine("Invalid amount! Please enter a positive number.");
                    continue;
                }

                return amount;
            }
        }

        public static string ReadPersonalId(string prompt)
        {
            while (true)
            {
                string input = ReadString(prompt);

                if (IsExitCommand(input))
                    return input;

                if (!Regex.IsMatch(input, @"^\d{11}$"))
                {
                    Console.WriteLine("Invalid personal ID format! Must be 11 digits");
                    continue;
                }

                return input;
            }
        }

        public static string ReadPin(string prompt)
        {
            while (true)
            {
                string input = ReadString(prompt);

                if (IsExitCommand(input))
                    return input;

                if (!Regex.IsMatch(input, @"^\d{4}$"))
                {
                    Console.WriteLine("Invalid PIN format! Must be 4 digits");
                    continue;
                }

                return input;
            }
        }

        public static int ReadMenuOption(string prompt, int min, int max)
        {
            while (true)
            {
                string input = ReadString(prompt);

                if (IsExitCommand(input))
                    return -1;

                if (!int.TryParse(input, out int choice) || choice < min || choice > max)
                {
                    Console.WriteLine($"Invalid option. Please enter a number between {min} and {max}");
                    continue;
                }

                return choice;
            }
        }

        public static bool ReadYesNoOrNumber(string prompt)
        {
            while (true)
            {
                string input = ReadString(prompt).ToLower();

                if (IsExitCommand(input)) return false;
                if (input == "1" || input == "yes") return true;
                if (input == "2" || input == "no") return false;

                Console.WriteLine("Invalid input! Enter 1/2 or yes/no.");
            }
        }


        public static bool IsExitCommand(string input)
        {
            return input.ToLower().Trim() == "exit";
        }
    }
}
