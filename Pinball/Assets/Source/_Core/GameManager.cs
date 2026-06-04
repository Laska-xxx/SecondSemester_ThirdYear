using Feature.Balls;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace Core
{
    public class GameManager : IDisposable
    {
        public event Action OnGameOver;

        private BallManager _ballManager;
        private InputListener _inputListener;

        [Inject]
        public GameManager(BallManager ballManager, InputListener inputListener)
        {
            _ballManager = ballManager;
            _inputListener = inputListener;

            _ballManager.OnBallsDepleted += OBallsDepleted;
            _inputListener.OnRestartPressed += OnRestart;
        }

        public void Dispose()
        {
            _ballManager.OnBallsDepleted -= OBallsDepleted;
            _inputListener.OnRestartPressed -= OnRestart;
        }

        private void OBallsDepleted()
        {
            Time.timeScale = 0;
            OnGameOver?.Invoke();
        }

        public void OnRestart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            Time.timeScale = 1;
        }
    }
}