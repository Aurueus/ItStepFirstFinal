using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace hangman.services
{
    public class WordGenerator
    {
        private static readonly List<string> Words = new List<string>
        {
            "apple", "banana", "orange", "grape", "kiwi",
            "strawberry", "pineapple", "blueberry", "peach", "watermelon"
        };

        public static string GetRandomWord()
        {
            Random random = new Random();
            int index = random.Next(Words.Count);
            return Words[index];
        }
    }
}