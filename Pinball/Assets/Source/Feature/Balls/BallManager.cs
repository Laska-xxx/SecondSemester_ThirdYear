using Feature.Score;
using System;
using UnityEngine;
using Zenject;

namespace Feature.Balls
{
    public class BallManager
    {
        public event Action OnBallSpawned;
        public event Action OnBallFall;
        public event Action OnBallsDepleted;

        private Ball.Factory _ballFactory;
        private ScoreManager _scoreManager;
        private Transform _spawnPos;
        private int MaxBalls = 3;
        private Ball _currentBall;

        public int CurBallsCount { get; private set; }
        public bool IsBallActive { get; private set; } = false;

        [Inject]
        public BallManager(Ball.Factory ballFactory, ScoreManager scoreManager, int maxBalls, Transform spownPos)
        {
            _ballFactory = ballFactory;
            _scoreManager = scoreManager;
            MaxBalls = maxBalls;
            _spawnPos = spownPos;
            CurBallsCount = MaxBalls;

            SpawnBall();
        }

        public void SpawnBall()
        {
            if (IsBallActive || CurBallsCount <= 0) 
                return;

            _currentBall = _ballFactory.Create();
            _currentBall.transform.SetParent(_spawnPos);
            _currentBall.transform.localPosition = Vector3.zero;

            IsBallActive = true;
            CurBallsCount--;

            OnBallSpawned?.Invoke();
        }

        public void RegisterBallLost()
        {
            if (!IsBallActive) 
                return;

            IsBallActive = false;
            _scoreManager.ResetMultiplier();

            if (_currentBall != null)
            {
                /*UnityEngine.Object.Destroy(_currentBall.gameObject);*/
                _currentBall = null;
            }

            OnBallFall?.Invoke();

            if (CurBallsCount <= 0)
            {
                OnBallsDepleted?.Invoke();
                return;
            }

            SpawnBall();
        }
    }
}