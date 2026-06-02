using Core;
using UnityEngine;

namespace Player.States
{
    public class PlayerInvisState : PlayerState
    {
        private bool _isTransparent;

        public PlayerInvisState(PlayerComponents context, InputListener input) : base(context, input) { }

        public override void Enter()
        {
            Input.OnAttackPerformed += ToggleInvis;
        }

        public override void Update()
        {
        }

        public override void Exit()
        {
            Input.OnAttackPerformed -= ToggleInvis;
        }

        private void ToggleInvis()
        {
            if (Context.SpriteRenderers == null) 
                return;

            _isTransparent = !_isTransparent;
            Color color = Context.SpriteRenderers[0].color;
            color.a = _isTransparent ? 0.5f : 1.0f;

            foreach (var spriteRenderers in Context.SpriteRenderers)
            {
                spriteRenderers.color = color;
            }
        }
    }
}