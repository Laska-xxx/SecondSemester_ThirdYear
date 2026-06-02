using Features.Score;
using Services.Audio;
using Services.Fade;
using Services.Save;
using Signals;
using States;
using Zenject;

namespace UI.ScoreMenu
{
    public class ScoreMenuController : IUIState
    {
        private readonly ScoreMenuView _view;
        private readonly Score _score;
        private readonly SignalBus _signalBus;
        private readonly IFadeService _fadeService;
        private readonly ISoundPlayer _soundPlayer;
        private readonly ISaver _saver;

        [Inject]
        public ScoreMenuController(ScoreMenuView view, Score score, SignalBus signalBus, IFadeService fadeService, ISoundPlayer soundPlayer, ISaver saver)
        {
            _view = view;
            _score = score;
            _signalBus = signalBus;
            _fadeService = fadeService;
            _soundPlayer = soundPlayer;
            _saver = saver;
        }

        public void Enter()
        {
            _view.OnCloseClicked += OnCloseClicked;
            _view.OnCollectClicked += OnCollectClicked;

            _view.UpdateScoreText(_score.CurrentScore);

            _fadeService.FadeIn(_view.Background, 0.5f);
            _soundPlayer.PlayOpenSound();
        }

        public void Exit()
        {
            _view.OnCloseClicked -= OnCloseClicked;
            _view.OnCollectClicked -= OnCollectClicked;

            _fadeService.FadeOut(_view.Background, 0.5f);
            _soundPlayer.PlayCloseSound();
            _saver.SaveScore();
        }

        private void OnCloseClicked()
        {
            _signalBus.Fire<ClosePanelSignal>();
        }

        private void OnCollectClicked()
        {
            _score.AddPoint();
            _view.UpdateScoreText(_score.CurrentScore);
        }
    }
}