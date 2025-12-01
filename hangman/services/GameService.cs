using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using hangman.models;

namespace hangman.services
{
    public class GameService
    {
        public static int startGame()
        {
            int points = 0;
            string wordToGuess = WordGenerator.GetRandomWord();
            HashSet<char> correctLetters = new HashSet<char>(wordToGuess);
            HashSet<char> guessedLetters = new HashSet<char>();
            int maxAttempts = 6;
            int attemptsLeft = maxAttempts;
            DisplayService.PrintWorldLength(wordToGuess);
            while(attemptsLeft > 0)
            {
                string guessInput = InputAnalyzer.AnalyzeTheInput("\nEnter your guess: ");
                if (InputAnalyzer.IsExitCommand(guessInput))
                {
                    Console.WriteLine("Exiting the game. Goodbye!");
                    return 0;
                }
                char guessLetter = InputAnalyzer.AnalyzeTheGuess(guessInput);
                if (guessedLetters.Contains(guessLetter))
                {
                    Console.WriteLine("You already guessed that letter. Try again.");
                    continue;
                }
                else if (wordToGuess.Contains(guessLetter))
                {
                    guessedLetters.Add(guessLetter);
                    Console.WriteLine("Good guess!");
                    DisplayService.PrintCurrentProgress(wordToGuess, guessedLetters);
                    if (correctLetters.SetEquals(guessedLetters))
                    {
                        points = attemptsLeft * 10;
                        Console.WriteLine($"Congratulations! You've guessed the word '{wordToGuess}'. Your score: {points} points.");
                        return points;
                    }
                }
                else
                {
                    attemptsLeft--;
                    Console.WriteLine($"Wrong guess! Attempts left: {attemptsLeft}");
                }

            }
            string finalChance = InputAnalyzer.AnalyzeTheInput("You've run out of attempts! You have the chance to guess the word one last time: ");
            if (finalChance.ToLower().Trim() == wordToGuess)
            {
                points = 10;
                Console.WriteLine($"Congratulations! You've guessed the word '{wordToGuess}'. Your score: {points} points.");
                return points;
            }
            else
            {
                Console.WriteLine($"Sorry, you've lost! The correct word was '{wordToGuess}'.");
                return 0;
            }
        }

        public static void EndGame(int points, string playerName)
        {
            if (points > 0)
            {
                Score newScore = new Score(playerName, points);
                ScoreService.SaveScore(newScore);
                Console.WriteLine("Your score has been saved.");
            }
            else
            {
                Console.WriteLine("No score to save.");
            }
        }
    }
}