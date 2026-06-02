using Core;

namespace GameState
{
    public abstract class GameState : BaseState
    {
        protected readonly GameContext Context;
        protected readonly StateMachine GameStateMachine;

        protected GameState(GameContext context, StateMachine gameStateMachine)
        {
            Context = context;
            GameStateMachine = gameStateMachine;
        }
    }
}