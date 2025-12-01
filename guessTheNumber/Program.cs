using System;
using GuessTheNumber.Services;
using GuessTheNumber.Models;

namespace GuessTheNumber
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("The Guess The Number Game! (type 'exit' to quit)");
            while (true)
            {
                try
                {
                    string nameInput = InputAnalyzer.AnalyzeTheInput("Enter your name:");
                    if (InputAnalyzer.IsExitCommand(nameInput)) break;

                    string difficultyInput = InputAnalyzer.AnalyzeTheInput("Select difficulty (easy(1), medium(2), hard(3)):");
                    if (InputAnalyzer.IsExitCommand(difficultyInput)) break;

                    Difficulty difficulty = InputAnalyzer.AnalyzeTheDifficulty(difficultyInput);

                    GameService gameService = new GameService();
                    int points = gameService.StartGame(difficulty);

                    if (points > 0)
                    {
                        ScoreService.SaveScore(nameInput, points);
                    }

                    ScoreService.DisplayTopScores(5);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}