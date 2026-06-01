using Core.OwnEventSystem;
using Resource;
using StateMachine;

namespace UI.AddMenu
{
    public class AddMenuController : IState, IGameEventListener
    {
        private readonly AddMenuView _view;
        private readonly ResourcePool _pool;
        private readonly GameEventSO _addEvent;

        private ResourceType _selectedType;
        private int _selectedAmount;

        public AddMenuController(AddMenuView view, ResourcePool pool, GameEventSO addEvent)
        {
            _view = view;
            _pool = pool;
            _addEvent = addEvent;
        }

        public void Enter()
        {
            _view.InitDropdown();
            _view.ResetInputs();
            _view.Show();
            _view.AddClicked += HandleAddRequest;
            _addEvent.RegisterObserver(this);
        }

        public void Exit()
        {
            _view.AddClicked -= HandleAddRequest;
            _addEvent.RemoveObserver(this);
            _view.Hide();
        }

        private void HandleAddRequest(ResourceType type, int amount)
        {
            _selectedType = type;
            _selectedAmount = amount;
            _addEvent.Notify();
        }

        public void OnEventRaised()
        {
            _pool.AddResource(_selectedType, _selectedAmount);
            _view.ResetInputs();
        }
    }
}