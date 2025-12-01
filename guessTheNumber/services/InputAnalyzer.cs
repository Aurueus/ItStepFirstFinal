using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System;
using GuessTheNumber.Models;

namespace GuessTheNumber.Services
{
    public static class InputAnalyzer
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

        public static Difficulty AnalyzeTheDifficulty(string difficulty)
        {
            return difficulty.ToLower().Trim() switch
            {
                "easy" => Difficulty.Easy,
                "1" => Difficulty.Easy,
                "medium" => Difficulty.Medium,
                "2" => Difficulty.Medium,
                "hard" => Difficulty.Hard,
                "3" => Difficulty.Hard,
                _ => throw new ArgumentException("Invalid difficulty level")
            };
        }

        public static int AnalyzeTheGuess(string guess)
        {
            if (!int.TryParse(guess, out int result))
            {
                throw new ArgumentException("Invalid number format");
            }
            return result;
        }
    }
}