using Core;
using UnityEngine;

namespace GameState
{
    public class FinalState : GameState
    {
        public FinalState(GameContext context, StateMachine gameStateMachine) : base(context, gameStateMachine) { }

        public override void Enter()
        {
            Time.timeScale = 1f;

            Context.Input.DisablePlayerInput();

            Context.PlayerStateMachine.ChangeState(null);

            Context.Movement.SetMovementActive(false);

            if (Context.PlayerComponents.RedZoneObject != null)
                Context.PlayerComponents.RedZoneObject.SetActive(false);

            if (Context.PlayerComponents.SpriteRenderers != null)
            {
                foreach (var spriteRenderers in Context.PlayerComponents.SpriteRenderers)
                {
                    spriteRenderers.color = Color.green;
                }
            }
        }

        public override void Update() { }
        public override void Exit() { }
    }
}