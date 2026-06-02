using Signals;
using States;
using Zenject;

namespace UI.MainMenu
{
    public class MainMenuController : IUIState
    {
        private readonly MainMenuView _view;
        private readonly SignalBus _signalBus;

        [Inject]
        public MainMenuController(MainMenuView view, SignalBus signalBus)
        {
            _view = view;
            _signalBus = signalBus;
        }

        public void Enter()
        {
            _view.SetInteractable(true);
            _view.OnOpenClicked += OnOpenClicked;
        }

        public void Exit()
        {
            _view.SetInteractable(false);
            _view.OnOpenClicked -= OnOpenClicked;
        }

        private void OnOpenClicked()
        {
            _signalBus.Fire<OpenPanelSignal>();
        }
    }
}