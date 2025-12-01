using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using guessTheNumber.models;

namespace GuessTheNumber.Services
{
    public class ScoreService
    {
        private static readonly string filePath = Path.Combine("data", "scores.csv");

        public static List<Score> LoadScores()
        {
            var scores = new List<Score>();

            if (!System.IO.File.Exists(filePath))
            {
                return scores;
            }

            var lines = System.IO.File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length == 2 &&
                    int.TryParse(parts[1], out int points))
                {
                    scores.Add(new Score(parts[0], points));
                }
            }

            return scores;
        }

        public static void SaveScore(string playerName, int points)
        {
            string? dir = Path.GetDirectoryName(filePath) ?? "data";
            Directory.CreateDirectory(dir);

            List<Score> scores = LoadScores();

            scores.Add(new Score(playerName, points));

            string[] lines = scores.Select<Score, string>(s => s.PlayerName + "," + s.Points).ToArray();

            File.WriteAllLines(filePath, lines);
        }

        public static void DisplayTopScores(int topN)
        {
            List<Score> scores = LoadScores();
            List<Score> topScores = scores
                .OrderByDescending(s => s.Points)
                .Take(topN)
                .ToList();


            Console.WriteLine("Top Scores:");
            foreach (var score in topScores)
            {
                Console.WriteLine(score.ToString());
            }
        }
    }
}