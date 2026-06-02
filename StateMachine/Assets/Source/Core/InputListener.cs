using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core
{
    public class InputListener : GameInput.IPlayerActions, GameInput.IUIActions, IDisposable
    {
        private readonly GameInput _controls;

        public event Action<Vector2> OnMoveChanged;
        public event Action OnAttackPerformed;
        public event Action OnCycleStatePerformed;

        public event Action OnSwitchPausePerformed;
        public event Action OnFinalPerformed;

        public InputListener()
        {
            _controls = new GameInput();

            _controls.Player.SetCallbacks(this);
            _controls.UI.SetCallbacks(this);
        }

        public void EnablePlayerInput() => _controls.Player.Enable();
        public void DisablePlayerInput() => _controls.Player.Disable();
        public void EnableSystemInput() => _controls.UI.Enable();
        public void DisableSystemInput() => _controls.UI.Disable();

        public void OnMove(InputAction.CallbackContext context)
        {
            OnMoveChanged?.Invoke(context.ReadValue<Vector2>());
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if (context.performed) OnAttackPerformed?.Invoke();
        }

        public void OnSwitchState(InputAction.CallbackContext context)
        {
            if (context.performed) OnCycleStatePerformed?.Invoke();
        }

        public void OnSwitchPause(InputAction.CallbackContext context)
        {
            if (context.performed) OnSwitchPausePerformed?.Invoke();
        }

        public void OnFinal(InputAction.CallbackContext context)
        {
            if (context.performed) OnFinalPerformed?.Invoke();
        }

        public void Dispose()
        {
            _controls.Dispose();
        }
    }
}