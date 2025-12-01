using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using hangman.models;
namespace hangman.services
{
    public class ScoreService
    {
        private static readonly string ScoreFilePath = Path.Combine("data", "hangman_scores.xml");

        public static List<Score> LoadScores()
        {
            List<Score> scores = new List<Score>();

            if (!File.Exists(ScoreFilePath))
            {
                return scores;
            }

            XmlDocument doc = new XmlDocument();
            doc.Load(ScoreFilePath);
            XmlNodeList scoreNodes = doc.SelectNodes("/Scores/Score");

            foreach (XmlNode node in scoreNodes)
            {
                string playerName = node["PlayerName"].InnerText;
                int points = int.Parse(node["Points"].InnerText);
                scores.Add(new Score(playerName, points));
            }

            return scores;
        }

        public static void SaveScore(Score score)
        {
            XmlDocument doc = new XmlDocument();

            if (File.Exists(ScoreFilePath))
            {
                doc.Load(ScoreFilePath);
            }
            else
            {
                XmlDeclaration declaration = doc.CreateXmlDeclaration("1.0", "UTF-8", null);
                doc.AppendChild(declaration);
                XmlElement root = doc.CreateElement("Scores");
                doc.AppendChild(root);
            }

            XmlElement scoreElement = doc.CreateElement("Score");

            XmlElement playerNameElement = doc.CreateElement("PlayerName");
            playerNameElement.InnerText = score.PlayerName;
            scoreElement.AppendChild(playerNameElement);

            XmlElement pointsElement = doc.CreateElement("Points");
            pointsElement.InnerText = score.Points.ToString();
            scoreElement.AppendChild(pointsElement);

            doc.DocumentElement.AppendChild(scoreElement);
            Directory.CreateDirectory(Path.GetDirectoryName(ScoreFilePath));
            doc.Save(ScoreFilePath);
        }

        public static void DisplayTopScores(int topN)
        {
            List<Score> scores = LoadScores();
            var topScores = scores.OrderByDescending(s => s.Points).Take(topN).ToList();

            Console.WriteLine("\nTop Scores:");
            foreach (var score in topScores)
            {
                Console.WriteLine(score.ToString());
            }
        }
    }
}