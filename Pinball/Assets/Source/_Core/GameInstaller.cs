using Feature.Audio;
using Feature.Balls;
using Feature.Envairoment.Bonuses;
using Feature.Score;
using UnityEngine;
using Zenject;

namespace Core
{
    public class GameInstaller : MonoInstaller
    {
        [Header("Ball Manager Settings")]
        [SerializeField] private Ball ballPrefab;
        [SerializeField] private int ballCount;
        [SerializeField] private Transform spawnPos;

        [Header("Bonus Settings")]
        [SerializeField] private Bonus bonusPrefab;

        [Header("Audio Settings")]
        [SerializeField] private AudioManager audioManager;

        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<InputListener>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<ScoreManager>().AsSingle();
            Container.BindInterfacesAndSelfTo<BallManager>().AsSingle().WithArguments(ballCount, spawnPos);
            Container.BindInterfacesAndSelfTo<GameManager>().AsSingle();
            Container.Bind<AudioManager>().FromInstance(audioManager).AsSingle();

            InstallFactorys();
        }

        private void InstallFactorys()
        {
            Container.BindFactory<Ball, Ball.Factory>().FromComponentInNewPrefab(ballPrefab);

            Container.BindMemoryPool<Bonus, Bonus.Pool>().WithInitialSize(5).FromComponentInNewPrefab(bonusPrefab);
        }
    }
}