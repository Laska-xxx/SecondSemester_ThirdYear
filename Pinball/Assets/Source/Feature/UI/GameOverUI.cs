using Core;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Feature.UI
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private GameObject gameOverCanvas;
        [SerializeField] private Button restartButton;

        private GameManager _gameManager;

        [Inject]
        public void Init(GameManager gameManager)
        {
            _gameManager = gameManager;
        }

        private void OnEnable()
        {
            _gameManager.OnGameOver += ShowPanel;
            restartButton.onClick.AddListener(_gameManager.OnRestart);

            gameOverCanvas.SetActive(false);
        }

        private void OnDisable()
        {
            _gameManager.OnGameOver -= ShowPanel;
            restartButton.onClick.RemoveAllListeners();
        }

        private void ShowPanel()
        {
            gameOverCanvas.SetActive(true);
        }
    }
}