using Signals;
using System;
using UI.MainMenu;
using UI.ScoreMenu;
using Zenject;

public class UISwitcher : IInitializable, IDisposable
{
    private readonly SignalBus _signalBus;
    private readonly MainMenuController _mainController;
    private readonly ScoreMenuController _scoreController;

    [Inject]
    public UISwitcher(SignalBus signalBus, MainMenuController mainController, ScoreMenuController scoreController)
    {
        _signalBus = signalBus;
        _mainController = mainController;
        _scoreController = scoreController;
    }

    public void Initialize()
    {
        _signalBus.Subscribe<OpenPanelSignal>(OnOpenPanel);
        _signalBus.Subscribe<ClosePanelSignal>(OnClosePanel);

        _mainController.Enter();
    }

    private void OnOpenPanel()
    {
        _mainController.Exit();
        _scoreController.Enter();
    }

    private void OnClosePanel()
    {
        _scoreController.Exit();
        _mainController.Enter();
    }

    public void Dispose()
    {
        _signalBus.Unsubscribe<OpenPanelSignal>(OnOpenPanel);
        _signalBus.Unsubscribe<ClosePanelSignal>(OnClosePanel);
    }
}
