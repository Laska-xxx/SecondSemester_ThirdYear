using Feature.Audio;
using Feature.Balls;
using Feature.Score;
using UnityEngine;
using Zenject;

namespace Feature.Envairoment.Obstacles
{
    public abstract class AObstacle : MonoBehaviour, IScorable
    {
        [field: SerializeField] public int ScoreValue { get; private set; } = 50;

        protected ScoreManager _scoreManager;
        protected AudioManager _audioManager;

        [Inject]
        public void Init(ScoreManager scoreManager, AudioManager audioManager)
        {
            _scoreManager = scoreManager;
            _audioManager = audioManager;
        }

        public void AwardScore(ScoreManager scoreManager)
        {
            scoreManager.AddScore(ScoreValue);
        }

        protected virtual void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.TryGetComponent<Ball>(out var ball))
            {
                ProcessCollision(ball, collision);
                AwardScore(_scoreManager);
                _audioManager.PlayBounceSound();
            }
        }

        protected abstract void ProcessCollision(Ball ball, Collision collision);
    }
}