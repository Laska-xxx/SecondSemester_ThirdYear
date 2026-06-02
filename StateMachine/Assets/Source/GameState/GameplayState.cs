using Core;

namespace GameState
{
    public class GameplayState : GameState
    {
        public GameplayState(GameContext context, StateMachine gameStateMachine) : base(context, gameStateMachine) { }

        public override void Enter()
        {
            Context.Input.EnablePlayerInput();
            Context.Input.OnSwitchPausePerformed += SwitchPause;
            Context.Input.OnFinalPerformed += TriggerFinal;
        }

        public override void Update() { }

        public override void Exit()
        {
            Context.Input.DisablePlayerInput();
            Context.Input.OnSwitchPausePerformed -= SwitchPause;
            Context.Input.OnFinalPerformed -= TriggerFinal;
        }

        private void SwitchPause() => GameStateMachine.ChangeState(new PauseState(Context, GameStateMachine));
        private void TriggerFinal() => GameStateMachine.ChangeState(new FinalState(Context, GameStateMachine));
    }
}