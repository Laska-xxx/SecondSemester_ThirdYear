using Core;
using Features.Score;
using Services.Audio;
using Services.Fade;
using Services.Save;
using Signals;
using States;

namespace UI.ScoreMenu
{
    public class ScoreMenuController : IUIState
    {
        private readonly ScoreMenuView _view;
        private readonly IService _serviceLocator;
        private readonly Score _score;
        private readonly SignalBus _signalBus;

        public ScoreMenuController(ScoreMenuView view, IService serviceLocator, Score score, SignalBus signalBus)
        {
            _view = view;
            _serviceLocator = serviceLocator;
            _score = score;
            _signalBus = signalBus;
        }

        public void Enter()
        {
            _view.OnCloseClicked += OnCloseClicked;
            _view.OnCollectClicked += OnCollectClicked;

            _view.UpdateScoreText(_score.CurrentScore);

            _serviceLocator.GetService<IFadeService>().FadeIn(_view.Background, 0.5f);
            _serviceLocator.GetService<ISoundPlayer>().PlayOpenSound();
        }

        public void Exit()
        {
            _view.OnCloseClicked -= OnCloseClicked;
            _view.OnCollectClicked -= OnCollectClicked;

            _serviceLocator.GetService<IFadeService>().FadeOut(_view.Background, 0.5f);
            _serviceLocator.GetService<ISoundPlayer>().PlayCloseSound();
            _serviceLocator.GetService<ISaver>().SaveScore();
        }

        private void OnCloseClicked() => _signalBus.Fire(new ClosePanelSignal());

        private void OnCollectClicked()
        {
            _score.AddPoint();
            _view.UpdateScoreText(_score.CurrentScore);
        }
    }
}