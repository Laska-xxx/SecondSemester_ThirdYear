using Core;
using UnityEngine;

namespace Player.States
{
    public class PlayerShootState : PlayerState
    {
        public PlayerShootState(PlayerComponents context, InputListener input) : base(context, input) { }

        public override void Enter()
        {
            Input.OnAttackPerformed += Shoot;
        }

        public override void Update()
        {
        }

        public override void Exit()
        {
            Input.OnAttackPerformed -= Shoot;
        }

        private void Shoot()
        {
            if (Context.ProjectilePrefab != null && Context.FirePoint != null)
            {
                Object.Instantiate(Context.ProjectilePrefab, Context.FirePoint.position, Context.FirePoint.rotation);
            }
        }
    }
}