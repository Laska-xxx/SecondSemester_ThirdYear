using Core;

namespace Player.States
{
    public abstract class PlayerState : BaseState
    {
        protected readonly PlayerComponents Context;
        protected readonly InputListener Input;

        protected PlayerState(PlayerComponents context, InputListener input)
        {
            Context = context;
            Input = input;
        }
    }
}