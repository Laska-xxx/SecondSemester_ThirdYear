using Core.OwnEventSystem;
using Resource;
using StateMachine;

namespace UI.RemoveMenu
{
    public class RemoveMenuController : IState, IGameEventListener
    {
        private readonly RemoveMenuView _view;
        private readonly ResourcePool _pool;
        private readonly GameEventSO _removeEvent;

        private ResourceType _pendingType;
        private int _pendingAmount;

        public RemoveMenuController(RemoveMenuView view, ResourcePool pool, GameEventSO removeEvent)
        {
            _view = view;
            _pool = pool;
            _removeEvent = removeEvent;
        }

        public void Enter()
        {
            _view.InitDropdown();
            _view.ResetInputs();
            _view.Show();
            _view.RemoveClicked += HandleRemoveRequest;
            _removeEvent.RegisterObserver(this);
        }

        public void Exit()
        {
            _view.RemoveClicked -= HandleRemoveRequest;
            _removeEvent.RemoveObserver(this);
            _view.Hide();
        }

        private void HandleRemoveRequest(ResourceType type, int amount)
        {
            _pendingType = type;
            _pendingAmount = amount;
            _removeEvent.Notify();
        }

        public void OnEventRaised()
        {
            _pool.RemoveResource(_pendingType, _pendingAmount);
            _view.ResetInputs();
        }
    }
}