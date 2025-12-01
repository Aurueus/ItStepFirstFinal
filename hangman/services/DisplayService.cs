using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace hangman.services
{
    public class DisplayService
    {
        public static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to Hangman!");
            Console.WriteLine("Try to guess the word letter by letter");
            Console.WriteLine("Type 'exit' to quit the game at any time");
        }
        public static void PrintWorldLength(string word)
        {
            Console.WriteLine("The word to guess has the following letters: ");
            for (int i = 0; i < word.Length; i++)
            {
                Console.Write("_ ");
            }
        }

        public static void PrintCurrentProgress(string word, HashSet<char> guessedLetters)
        {
            for (int i = 0; i < word.Length; i++)
            {
                if (guessedLetters.Contains(word[i]))
                {
                    Console.Write(word[i] + " ");
                }
                else
                {
                    Console.Write("_ ");
                }
            }
            Console.WriteLine();
        }
    }
}