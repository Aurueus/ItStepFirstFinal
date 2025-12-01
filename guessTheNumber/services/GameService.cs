using System;
using GuessTheNumber.Models;

namespace GuessTheNumber.Services
{
    public class GameService
    {

        public int StartGame(Difficulty difficulty)
        {
            int targetNumber = GenerateNumber.Generate(difficulty);
            int attempts = 0;
            int points = 0;
            int maxAttempts = 10;

            int maxNumber = difficulty switch
            {
                Difficulty.Easy => 15,
                Difficulty.Medium => 25,
                Difficulty.Hard => 50,
                _ => throw new NotImplementedException()
            };

            Console.WriteLine($"Guess the number between 1 and {maxNumber}! Type 'exit' to quit.");

            while (attempts < maxAttempts)
            {
                try
                {
                    string guessInput = InputAnalyzer.AnalyzeTheInput("Enter your guess:");
                    if (InputAnalyzer.IsExitCommand(guessInput)) break;

                    int guess = InputAnalyzer.AnalyzeTheGuess(guessInput);
                    attempts++;

                    if (guess == targetNumber)
                    {
                        points = CalculatePoints(difficulty, attempts);
                        Console.WriteLine($"Congratulations! You've guessed the number {targetNumber} in {attempts} attempts. You earned {points} points.");
                        break;
                    }

                    Console.WriteLine(guess < targetNumber ? "Too low! Try again." : "Too high! Try again.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            if (points == 0)
                Console.WriteLine($"Game over! The correct number was {targetNumber}. You earned {points} points.");

            return points;
        }

        public static int CalculatePoints(Difficulty difficulty, int attemptsUsed)
        {
            int maxAttempts = 10;

            int multiplier = difficulty switch
            {
                Difficulty.Easy => 5,
                Difficulty.Medium => 10,
                Difficulty.Hard => 15,
                _ => 1
            };

            int remainingAttempts = maxAttempts - attemptsUsed + 1;
            if (remainingAttempts < 0) remainingAttempts = 0;

            return multiplier * remainingAttempts;
        }

    }
}