using System;

namespace Feature.Score
{
    public class ScoreManager
    {
        public event Action<int> OnScoreChanged;

        public int CurrentScore { get; private set; }
        public int CurrentMultiplier { get; private set; } = 1;

        public void AddScore(int points)
        {
            CurrentScore += points * CurrentMultiplier;
            CurrentMultiplier++; 

            OnScoreChanged?.Invoke(CurrentScore);
        }

        public void ResetMultiplier()
        {
            CurrentMultiplier = 1;
        }
    }
}