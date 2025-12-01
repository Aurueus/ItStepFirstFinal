using System;
using hangman.services;
using hangman.models;

//TO-DO: Better points calculation based on word length and attempts left

namespace hangman
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("The Hangman Game! (type 'exit' to quit)");
            while (true)
            {
                try
                {
                    string nameInput = InputAnalyzer.AnalyzeTheInput("Enter your name:");
                    if (InputAnalyzer.IsExitCommand(nameInput)) break;

                    int points = GameService.startGame();

                    if (points > 0)
                    {
                        ScoreService.SaveScore(new Score(nameInput, points));
                    }

                    ScoreService.DisplayTopScores(10);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}
