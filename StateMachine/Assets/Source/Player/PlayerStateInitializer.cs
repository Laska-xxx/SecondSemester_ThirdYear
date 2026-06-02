using Core;
using Player.States;
using System.Collections.Generic;

namespace Player
{
    public class PlayerStateInitializer
    {
        private readonly StateMachine _playerStateMachine;
        private readonly PlayerComponents _context;
        private readonly InputListener _input;

        private List<PlayerState> _states;
        private int _currentStateIndex;

        public PlayerStateInitializer(StateMachine playerStateMachine, PlayerComponents context, InputListener input)
        {
            _playerStateMachine = playerStateMachine;
            _context = context;
            _input = input;

            InitializeStates();
            _input.OnCycleStatePerformed += CyclePlayerState;
        }

        private void InitializeStates()
        {
            _states = new List<PlayerState>
            {
                new PlayerShootState(_context, _input),
                new PlayerAreaAttackState(_context, _input),
                new PlayerInvisState(_context, _input)
            };

            _currentStateIndex = 0;
            _playerStateMachine.ChangeState(_states[_currentStateIndex]);
        }

        private void CyclePlayerState()
        {
            _currentStateIndex = (_currentStateIndex + 1) % _states.Count;
            _playerStateMachine.ChangeState(_states[_currentStateIndex]);
        }

        public void Dispose()
        {
            _input.OnCycleStatePerformed -= CyclePlayerState;
        }
    }
}