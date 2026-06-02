using Player;
using Core;

namespace GameState
{
    public class GameContext
    {
        public InputListener Input { get; }
        public PlayerMovement Movement { get; }
        public PlayerComponents PlayerComponents { get; }
        public StateMachine PlayerStateMachine { get; }

        public GameContext(InputListener input, PlayerMovement movement, PlayerComponents playerComponents, StateMachine playerSM)
        {
            Input = input;
            Movement = movement;
            PlayerComponents = playerComponents;
            PlayerStateMachine = playerSM;
        }
    }
}