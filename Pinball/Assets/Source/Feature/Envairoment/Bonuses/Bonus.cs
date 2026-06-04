using Feature.Audio;
using Feature.Balls;
using Feature.Score;
using System;
using UnityEngine;
using Zenject;

namespace Feature.Envairoment.Bonuses
{
    [RequireComponent(typeof(Collider), typeof(Renderer))]
    public class Bonus : MonoBehaviour, IScorable
    {
        [field: SerializeField] public int ScoreValue { get; private set; }

        private ScoreManager _scoreManager;
        private IMemoryPool _pool;
        private Transform _currentSpawnPoint;
        private AudioManager _audioManager;

        public event Action<Bonus, Transform> OnCollected;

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

        public void Configure(BonusSettings settings, Transform spawnPoint, IMemoryPool pool)
        {
            ScoreValue = settings.ScoreValue;
            transform.localScale = new Vector3(settings.Scale, settings.Scale, settings.Scale);

            if (TryGetComponent<Renderer>(out var rend) && settings.Material != null)
                rend.material = settings.Material;

            _currentSpawnPoint = spawnPoint;
            transform.position = spawnPoint.position;
            _pool = pool;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<Ball>(out var ball))
            {
                AwardScore(_scoreManager);

                OnCollected?.Invoke(this, _currentSpawnPoint);
                _audioManager.PlayBonusSound();

                _pool.Despawn(this);
            }
        }

        public class Pool : MonoMemoryPool<BonusSettings, Transform, Bonus>
        {
            protected override void Reinitialize(BonusSettings settings, Transform spawnPoint, Bonus item)
            {
                item.Configure(settings, spawnPoint, this);
            }
        }
    }
}