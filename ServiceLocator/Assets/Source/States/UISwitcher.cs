using Core;
using Signals;
using UI.MainMenu;
using UI.ScoreMenu;

public class UISwitcher
{
    private readonly SignalBus _signalBus;
    private readonly MainMenuController _mainController;
    private readonly ScoreMenuController _scoreController;

    public UISwitcher(SignalBus signalBus, MainMenuController mainController, ScoreMenuController scoreController)
    {
        _signalBus = signalBus;
        _mainController = mainController;
        _scoreController = scoreController;

        _signalBus.Subscribe<OpenPanelSignal>(OnOpenPanel);
        _signalBus.Subscribe<ClosePanelSignal>(OnClosePanel);

        _mainController.Enter();
    }

    private void OnOpenPanel(OpenPanelSignal signal)
    {
        _mainController.Exit();
        _scoreController.Enter();
    }

    private void OnClosePanel(ClosePanelSignal signal)
    {
        _scoreController.Exit();
        _mainController.Enter();
    }

    public void UnsubscribeAll()
    {
        _signalBus.Unsubscribe<OpenPanelSignal>(OnOpenPanel);
        _signalBus.Unsubscribe<ClosePanelSignal>(OnClosePanel);
    }
}
