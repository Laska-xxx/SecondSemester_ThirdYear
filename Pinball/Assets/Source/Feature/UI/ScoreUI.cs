using Feature.Score;
using TMPro;
using UnityEngine;
using Zenject;

namespace Feature.UI
{
    public class ScoreUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI multiplierText;

        private ScoreManager _scoreManager;

        [Inject]
        public void Init(ScoreManager scoreManager)
        {
            _scoreManager = scoreManager;
        }

        private void OnEnable()
        {
            _scoreManager.OnScoreChanged += UpdateScoreText;

            UpdateScoreText(_scoreManager.CurrentScore);
        }

        private void OnDisable()
        {
            _scoreManager.OnScoreChanged -= UpdateScoreText;
        }

        private void UpdateScoreText(int newScore)
        {
            scoreText.text = $"SCORE: {newScore}";

            multiplierText.text = $"x{_scoreManager.CurrentMultiplier}";
        }
    }
}