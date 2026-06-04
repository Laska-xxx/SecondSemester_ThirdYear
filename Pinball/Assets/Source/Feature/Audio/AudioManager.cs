using Core;
using Feature.Balls;
using UnityEngine;
using Zenject;

namespace Feature.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        [Header("Audio Clips")]
        [SerializeField] private AudioClip bounceClip;
        [SerializeField] private AudioClip bonusClip;
        [SerializeField] private AudioClip flipperClip;
        [SerializeField] private AudioClip fallClip;
        [SerializeField] private AudioClip gameOverClip;

        [Header("Settings")]
        [SerializeField] private float minPitch = 0.85f;
        [SerializeField] private float maxPitch = 1.15f;

        private AudioSource _audioSource;
        private BallManager _ballManager;
        private GameManager _gameManager;

        [Inject]
        public void Init(BallManager ballManager, GameManager gameManager)
        {
            _ballManager = ballManager;
            _gameManager = gameManager;
        }

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
        }

        private void OnEnable()
        {
            _ballManager.OnBallFall += PlayFallSound;
            _gameManager.OnGameOver += PlayGameOverSound;
        }

        private void OnDisable()
        {
            _ballManager.OnBallFall -= PlayFallSound;
            _gameManager.OnGameOver -= PlayGameOverSound;
        }

        public void PlayBounceSound()
        {
            if (bounceClip == null)
                return;

            _audioSource.pitch = Random.Range(minPitch, maxPitch);

            _audioSource.PlayOneShot(bounceClip);
        }

        public void PlayBonusSound()
        {
            if (bounceClip == null)
                return;

            _audioSource.pitch = Random.Range(minPitch, maxPitch);

            _audioSource.PlayOneShot(bonusClip);
        }

        public void PlayFlipperSound()
        {
            if (bounceClip == null)
                return;

            _audioSource.pitch = 1f;

            _audioSource.PlayOneShot(flipperClip);
        }

        private void PlayFallSound()
        {
            _audioSource.pitch = 1f;

            if (fallClip != null)
                _audioSource.PlayOneShot(fallClip);
        }

        private void PlayGameOverSound()
        {
            _audioSource.pitch = 1f;

            if (gameOverClip != null)
                _audioSource.PlayOneShot(gameOverClip);
        }
    }
}