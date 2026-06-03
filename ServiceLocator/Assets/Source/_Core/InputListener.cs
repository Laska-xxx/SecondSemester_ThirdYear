using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Core
{
    public class InputListener : GameInput.IPlayerActions, IDisposable
    {
        private GameInput _gameInput;

        public event Action OnShootAction;
        public Vector2 MoveInput { get; private set; }

        public InputListener()
        {
            _gameInput = new GameInput();

            _gameInput.Player.SetCallbacks(this);
            _gameInput.Enable();
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MoveInput = context.ReadValue<Vector2>();
        }

        public void OnShoot(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                OnShootAction?.Invoke();
            }
        }

        public void Dispose()
        {
            _gameInput.Dispose();
        }
    }
}