using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace hangman.services
{
    public class InputAnalyzer
    {
        public static string AnalyzeTheInput(string line)
        {
            Console.WriteLine(line);
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException("Input cannot be empty");
            }

            return input;
        }

        public static bool IsExitCommand(string input)
        {
            return input.ToLower().Trim().Equals("exit");
        }

        public static char AnalyzeTheGuess(string guess)
        {
            if (string.IsNullOrWhiteSpace(guess) || guess.Length != 1 || !char.IsLetter(guess[0]))
            {
                throw new ArgumentException("Invalid guess format");
            }
            return char.ToLower(guess[0]);
        }
    }
}