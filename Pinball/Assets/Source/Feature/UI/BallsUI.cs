using Feature.Balls;
using TMPro;
using UnityEngine;
using Zenject;

namespace Feature.UI
{
    public class BallsUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _ballsText;

        private BallManager _ballManager;

        [Inject]
        public void Init(BallManager ballManager)
        {
            _ballManager = ballManager;
        }

        private void OnEnable()
        {
            _ballManager.OnBallSpawned += UpdateBallsText;
            _ballManager.OnBallFall += UpdateBallsText;

            UpdateBallsText();
        }

        private void OnDisable()
        {
            _ballManager.OnBallSpawned -= UpdateBallsText;
            _ballManager.OnBallFall -= UpdateBallsText;
        }

        private void UpdateBallsText()
        {
            _ballsText.text = $"BALLS: {_ballManager.CurBallsCount}";
        }
    }
}