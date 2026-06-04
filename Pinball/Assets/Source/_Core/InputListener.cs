using System;
using UnityEngine.InputSystem;

namespace Core
{
    public class InputListener : IDisposable
    {
        public event Action OnLeftFlipperPressed;
        public event Action OnLeftFlipperReleased;
        public event Action OnRightFlipperPressed;
        public event Action OnRightFlipperReleased;

        public event Action OnPlungerPulled;
        public event Action OnPlungerReleased;

        public event Action OnRestartPressed;

        private GameInput _inputActions;

        public InputListener()
        {
            _inputActions = new GameInput();

            _inputActions.Player.LeftFlipper.performed += OnLeftFlipperPerformed;
            _inputActions.Player.LeftFlipper.canceled += OnLeftFlipperCanceled;

            _inputActions.Player.RightFlipper.performed += OnRightFlipperPerformed;
            _inputActions.Player.RightFlipper.canceled += OnRightFlipperCanceled;

            _inputActions.Player.Plunger.performed += OnPlungerPerformed;
            _inputActions.Player.Plunger.canceled += OnPlungerCanceled;

            _inputActions.Player.Restart.performed += OnRestartPerformed;

            _inputActions.Player.Enable();
        }

        public void Dispose()
        {
            if (_inputActions != null)
            {
                _inputActions.Player.Disable();

                _inputActions.Player.LeftFlipper.performed -= OnLeftFlipperPerformed;
                _inputActions.Player.LeftFlipper.canceled -= OnLeftFlipperCanceled;

                _inputActions.Player.RightFlipper.performed -= OnRightFlipperPerformed;
                _inputActions.Player.RightFlipper.canceled -= OnRightFlipperCanceled;

                _inputActions.Player.Plunger.performed -= OnPlungerPerformed;
                _inputActions.Player.Plunger.canceled -= OnPlungerCanceled;

                _inputActions.Player.Restart.performed -= OnRestartPerformed;
            }
        }

        private void OnLeftFlipperPerformed(InputAction.CallbackContext ctx) => OnLeftFlipperPressed?.Invoke();
        private void OnLeftFlipperCanceled(InputAction.CallbackContext ctx) => OnLeftFlipperReleased?.Invoke();

        private void OnRightFlipperPerformed(InputAction.CallbackContext ctx) => OnRightFlipperPressed?.Invoke();
        private void OnRightFlipperCanceled(InputAction.CallbackContext ctx) => OnRightFlipperReleased?.Invoke();

        private void OnPlungerPerformed(InputAction.CallbackContext ctx) => OnPlungerPulled?.Invoke();
        private void OnPlungerCanceled(InputAction.CallbackContext ctx) => OnPlungerReleased?.Invoke();

        private void OnRestartPerformed(InputAction.CallbackContext ctx) => OnRestartPressed?.Invoke();
    }
}