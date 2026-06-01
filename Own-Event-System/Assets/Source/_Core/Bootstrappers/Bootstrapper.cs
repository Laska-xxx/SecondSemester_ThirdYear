using Core.OwnEventSystem;
using Resource;
using StateMachine;
using UI.AddMenu;
using UI.MainMenu;
using UI.RemoveMenu;
using UnityEngine;

public class Bootstrapper : MonoBehaviour
{
    [SerializeField] private UIController uiController;

    [Header("Views")]
    [SerializeField] private MainMenuView mainMenuView;
    [SerializeField] private AddMenuView addMenuView;
    [SerializeField] private RemoveMenuView removeMenuView;

    [Header("Events")]
    [SerializeField] private GameEventSO resetEventSO;
    [SerializeField] private GameEventSO addEventSO;
    [SerializeField] private GameEventSO removeEventSO;

    private ResourcePool _resourcePool;

    private void Awake()
    {
        _resourcePool = new ResourcePool();

        UISwitcher switcher = new UISwitcher();
        MainMenuController mainMenuController = new MainMenuController(mainMenuView, _resourcePool, resetEventSO);
        AddMenuController addMenuController = new AddMenuController(addMenuView, _resourcePool, addEventSO);
        RemoveMenuController removeMenuController = new RemoveMenuController(removeMenuView, _resourcePool, removeEventSO);

        uiController.Init(switcher, mainMenuController, addMenuController, removeMenuController);
    }
}
