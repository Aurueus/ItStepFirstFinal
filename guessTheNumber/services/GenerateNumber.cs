using System;
using GuessTheNumber.Models;

namespace GuessTheNumber.Services
{
    public static class GenerateNumber
    {
        private static readonly Random _random = new Random();

        public static int Generate(Difficulty difficulty)
        {
            return difficulty switch
            {
                Difficulty.Easy => _random.Next(1, 15),
                Difficulty.Medium => _random.Next(1, 25),
                Difficulty.Hard => _random.Next(1, 50),
                _ => throw new ArgumentOutOfRangeException(nameof(difficulty), "Invalid difficulty level")
            };
        }
    }
}