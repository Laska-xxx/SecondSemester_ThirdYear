using Features.Score;
using UnityEngine;

namespace Services.Save
{
    public class PlayerPrefsSaver : ISaver
    {
        private readonly Score _score;

        public PlayerPrefsSaver(Score score) => _score = score;

        public void SaveScore(string path = null)
        {
            PlayerPrefs.SetInt("SavedScore", _score.CurrentScore);
            PlayerPrefs.Save();
            Debug.Log($"PlayerPrefsSaver: Score value({_score.CurrentScore}) was saved..");
        }
    }
}