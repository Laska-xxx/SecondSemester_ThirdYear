using Core;
using UnityEngine;

namespace GameState
{
    public class PauseState : GameState
    {
        public PauseState(GameContext context, StateMachine gameStateMachine) : base(context, gameStateMachine) { }

        public override void Enter()
        {
            Time.timeScale = 0f;
            Context.Input.OnSwitchPausePerformed += Unpause;
        }

        public override void Update() { }

        public override void Exit()
        {
            Time.timeScale = 1f;
            Context.Input.OnSwitchPausePerformed -= Unpause;
        }

        private void Unpause() => GameStateMachine.ChangeState(new GameplayState(Context, GameStateMachine));
    }
}