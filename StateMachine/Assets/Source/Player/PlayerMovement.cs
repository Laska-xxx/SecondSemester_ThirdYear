using Core;
using UnityEngine;

namespace Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float speed = 5f;

        private Rigidbody2D _rb;
        private InputListener _inputListener;
        private Vector2 _moveDirection;
        private bool _canMove = true;
        private bool _isFacingRight = true;

        public void Init(InputListener inputListener)
        {
            _rb = GetComponent<Rigidbody2D>();

            _inputListener = inputListener;
            _inputListener.OnMoveChanged += UpdateDirection;
        }

        public void SetMovementActive(bool active)
        {
            _canMove = active;

            if (!active)
            {
                _moveDirection = Vector2.zero;
                _rb.linearVelocity = Vector2.zero;
            }
        }

        private void UpdateDirection(Vector2 direction)
        {
            if (_canMove) _moveDirection = direction;
        }

        private void Update()
        {
            if (!_canMove)
                return;

            HandleFlip();
        }

        private void FixedUpdate()
        {
            if (!_canMove)
                return;

            _rb.linearVelocity = _moveDirection * speed;
        }

        private void HandleFlip()
        {
            if (_moveDirection.x > 0f && !_isFacingRight)
            {
                Flip(0f);
            }
            else if (_moveDirection.x < 0f && _isFacingRight)
            {
                Flip(180f);
            }
        }

        private void Flip(float yRotation)
        {
            _isFacingRight = !_isFacingRight;

            transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
        }

        private void OnDestroy()
        {
            if (_inputListener != null)
            {
                _inputListener.OnMoveChanged -= UpdateDirection;
            }
        }
    }
}