using deVoid.Utils;
using SignalSystem;
using StateMachine;
using UI.AddMenu;
using UI.MainMenu;
using UI.RemoveMenu;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] private Button openMainMenuButton;
    [SerializeField] private Button openAddMenuButton;
    [SerializeField] private Button openRemoveMenuButton;

    private UISwitcher _switcher;
    private MainMenuController _mainMenuController;
    private AddMenuController _addMenuController;
    private RemoveMenuController _removeMenuController;

    public void Init(UISwitcher uiSwitcher, MainMenuController mainMenu, AddMenuController addMenu, RemoveMenuController removeMenu)
    {
        _mainMenuController = mainMenu;
        _addMenuController = addMenu;
        _removeMenuController = removeMenu;
        _switcher = uiSwitcher;

        SetupButtons();
        SetupSignals();

        _switcher.ChangeState(_mainMenuController);
    }

    private void SetupButtons()
    {
        openMainMenuButton.onClick.AddListener(() => Signals.Get<ResetMenuSignal>().Dispatch());
        openAddMenuButton.onClick.AddListener(() => Signals.Get<AddMenuSignal>().Dispatch());
        openRemoveMenuButton.onClick.AddListener(() => Signals.Get<RemoveMenuSignal>().Dispatch());
    }

    private void SetupSignals()
    {
        Signals.Get<ResetMenuSignal>().AddListener(ToMainMenu);
        Signals.Get<AddMenuSignal>().AddListener(ToAddMenu);
        Signals.Get<RemoveMenuSignal>().AddListener(ToRemoveMenu);
    }

    private void OnDestroy()
    {
        Signals.Get<ResetMenuSignal>().RemoveListener(ToMainMenu);
        Signals.Get<AddMenuSignal>().RemoveListener(ToAddMenu);
        Signals.Get<RemoveMenuSignal>().RemoveListener(ToRemoveMenu);
    }

    private void ToMainMenu()
    {
        _switcher.ChangeState(_mainMenuController);
    }

    private void ToAddMenu()
    {
        _switcher.ChangeState(_addMenuController);
    }

    private void ToRemoveMenu()
    {
        _switcher.ChangeState(_removeMenuController);
    }
}
