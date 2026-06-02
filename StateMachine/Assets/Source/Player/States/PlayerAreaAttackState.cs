using Core;

namespace Player.States
{
    public class PlayerAreaAttackState : PlayerState
    {
        public PlayerAreaAttackState(PlayerComponents context, InputListener input) : base(context, input) { }

        public override void Enter()
        {
            Input.OnAttackPerformed += ToggleAttackZone;
        }

        public override void Update()
        {
        }

        public override void Exit()
        {
            Input.OnAttackPerformed -= ToggleAttackZone;

            if (Context.RedZoneObject != null)
            {
                Context.RedZoneObject.SetActive(false);
            }
        }

        private void ToggleAttackZone()
        {
            if (Context.RedZoneObject != null)
            {
                Context.RedZoneObject.SetActive(!Context.RedZoneObject.activeSelf);
            }
        }
    }
}