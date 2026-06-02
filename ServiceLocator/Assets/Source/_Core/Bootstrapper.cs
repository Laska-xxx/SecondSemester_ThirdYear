using Features.Score;
using Services.Audio;
using Services.Fade;
using Services.Save;
using UI.MainMenu;
using UI.ScoreMenu;
using UnityEngine;

namespace Core
{
    public class Bootstrapper : MonoBehaviour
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

        private ServiceLocator _serviceLocator;
        private UISwitcher _uiSwitcher;

        private void Awake()
        {
            _serviceLocator = new ServiceLocator();
            var signalBus = new SignalBus();
            var score = new Score();

            var fadeService = new FadeService();
            var soundPlayer = new SoundPlayer(audioSource, openClip, closeClip);
            ISaver saver = useJsonSaver ? new JsonSaver(score) : new PlayerPrefsSaver(score);

            _serviceLocator.Register<IFadeService>(fadeService);
            _serviceLocator.Register<ISoundPlayer>(soundPlayer);
            _serviceLocator.Register<ISaver>(saver);

            var mainState = new MainMenuController(mainScreenView, signalBus);
            var panelState = new ScoreMenuController(panelScreenView, _serviceLocator, score, signalBus);

            _uiSwitcher = new UISwitcher(signalBus, mainState, panelState);

            panelScreenView.Background.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            _uiSwitcher?.UnsubscribeAll();
        }
    }
}
