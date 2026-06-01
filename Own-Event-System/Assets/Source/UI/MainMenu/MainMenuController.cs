using Core.OwnEventSystem;
using Resource;
using StateMachine;

namespace UI.MainMenu
{
    public class MainMenuController : IState, IGameEventListener
    {
        private readonly MainMenuView _view;
        private readonly ResourcePool _pool;
        private readonly GameEventSO _resetEvent;

        public MainMenuController(MainMenuView view, ResourcePool pool, GameEventSO resetEvent)
        {
            _view = view;
            _pool = pool;
            _resetEvent = resetEvent;
        }

        public void Enter()
        {
            _view.Show();
            _view.Render(_pool);
            _view.ResetClicked += HandleResetRequest;
            _resetEvent.RegisterObserver(this);
        }

        public void Exit()
        {
            _view.ResetClicked -= HandleResetRequest;
            _resetEvent.RemoveObserver(this);
            _view.Hide();
        }

        private void HandleResetRequest()
        {
            _resetEvent.Notify();
        }

        public void OnEventRaised()
        {
            _pool.Clear();
            _view.Render(_pool);
        }
    }
}