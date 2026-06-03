using UnityEngine;

namespace Services.Audio
{
    public class GameplayAudioService : IGameplayAudio
    {
        private readonly AudioSource _audioSource;
        private readonly AudioClip _shootClip;
        private readonly AudioClip _hitClip;

        public GameplayAudioService(AudioSource audioSource, AudioClip shootClip, AudioClip hitClip)
        {
            _audioSource = audioSource;
            _shootClip = shootClip;
            _hitClip = hitClip;
        }

        public void PlayShootSound() => _audioSource.PlayOneShot(_shootClip);
        public void PlayHitObstacleSound() => _audioSource.PlayOneShot(_hitClip);
    }
}