using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace guessTheNumber.models
{
    public class Score
    {
        public string PlayerName { get; set; }
        public int Points { get; set; }

        public Score(string playerName, int points)
        {
            PlayerName = playerName;
            Points = points;
        }

        public override string ToString()
        {
            return $"{PlayerName}: {Points} points";
        }
    }
}