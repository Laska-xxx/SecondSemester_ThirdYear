using Features.Score;
using Services.Audio;
using Services.Fade;
using Services.Save;
using Signals;
using UI.MainMenu;
using UI.ScoreMenu;
using UnityEngine;
using Zenject;

namespace Core
{
    public class SampleSceneInstaller : MonoInstaller
    {
        [Header("Views")]
        [SerializeField] private MainMenuView mainScreenView;
        [SerializeField] private ScoreMenuView panelScreenView;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip openClip;
        [SerializeField] private AudioClip closeClip;

        [Header("Save Settings")]
        [SerializeField] private bool useJsonSaver = false;

        public override void InstallBindings()
        {
            InstallSignalBus();
            InstallViews();
            InstallModels();
            InstallServices();
            InstallControllers();
        }

        private void InstallSignalBus()
        {
            SignalBusInstaller.Install(Container);

            Container.DeclareSignal<OpenPanelSignal>();
            Container.DeclareSignal<ClosePanelSignal>();
        }

        private void InstallViews()
        {
            Container.Bind<MainMenuView>().FromInstance(mainScreenView).AsSingle();
            Container.Bind<ScoreMenuView>().FromInstance(panelScreenView).AsSingle();
        }

        private void InstallModels()
        {
            Container.Bind<Score>().AsSingle();
        }

        private void InstallServices()
        {
            Container.Bind<IFadeService>().To<FadeService>().AsSingle();

            Container.Bind<ISoundPlayer>().To<SoundPlayer>().AsSingle().WithArguments(audioSource, openClip, closeClip);

            if (useJsonSaver)
                Container.Bind<ISaver>().To<JsonSaver>().AsSingle();
            else
                Container.Bind<ISaver>().To<PlayerPrefsSaver>().AsSingle();
        }

        private void InstallControllers()
        {
            Container.Bind<MainMenuController>().AsSingle();
            Container.Bind<ScoreMenuController>().AsSingle();
            Container.BindInterfacesAndSelfTo<UISwitcher>().AsSingle().NonLazy();
        }
    }
}