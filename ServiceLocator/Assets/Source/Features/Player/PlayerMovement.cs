using Core;
using UnityEngine;
using Zenject;

namespace Features.Player
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float speed = 5f;

        private Rigidbody2D _rb;
        private InputListener _inputListener;

        [Inject]
        public void Init(InputListener inputListener)
        {
            _inputListener = inputListener;
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            Vector2 moveDirection = _inputListener.MoveInput;
            _rb.linearVelocity = moveDirection * speed;
        }
    }
}