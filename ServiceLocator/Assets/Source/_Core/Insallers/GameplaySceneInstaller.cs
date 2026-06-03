using Features;
using Features.Player;
using Services.Audio;
using UnityEngine;
using Zenject;

namespace Core
{
    public class GameplaySceneInstaller : MonoInstaller
    {
        [Header("Player")]
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerShooter playerShooter;

        [Header("Shooting")]
        [SerializeField] private Bullet bulletPrefab;
        [SerializeField] private MovingTarget movingTarget;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip shootClip;
        [SerializeField] private AudioClip hitClip;

        public override void InstallBindings()
        {
            BindInput();
            BindAudio();
            BindGameplay();
        }

        private void BindInput()
        {
            Container.BindInterfacesAndSelfTo<InputListener>()
                .AsSingle()
                .NonLazy();
        }

        private void BindAudio()
        {
            Container.Bind<IGameplayAudio>()
                .To<GameplayAudioService>()
                .AsSingle()
                .WithArguments(audioSource, shootClip, hitClip);
        }

        private void BindGameplay()
        {
            Container.Bind<MovingTarget>()
                .FromInstance(movingTarget)
                .AsSingle();

            Container.BindMemoryPool<Bullet, BulletPool>()
                .WithInitialSize(10)
                .FromComponentInNewPrefab(bulletPrefab)
                .UnderTransformGroup("BulletPool");

            Container.QueueForInject(playerMovement);
            Container.QueueForInject(playerShooter);
        }
    }
}