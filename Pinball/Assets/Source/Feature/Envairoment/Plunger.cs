using Core;
using Feature.Balls;
using UnityEngine;
using Zenject;

namespace Feature.Envairoment
{
    [RequireComponent(typeof(Rigidbody))]
    public class Plunger : MonoBehaviour
    {
        [SerializeField] private float pullLength = 2f;
        [SerializeField] private float pullSpeed = 5f; 

        [SerializeField] private Vector3 pullDirection = Vector3.back;

        private Rigidbody _rigidbody;
        private Vector3 _startPosition;
        private bool _isPulling;

        private InputListener _inputListener;

        [Inject]
        public void Init(InputListener inputListener)
        {
            _inputListener = inputListener;
        }

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _startPosition = transform.position;
        }

        private void OnEnable()
        {
            _inputListener.OnPlungerPulled += Pull;
            _inputListener.OnPlungerReleased += Release;
        }

        private void OnDisable()
        {
            _inputListener.OnPlungerPulled -= Pull;
            _inputListener.OnPlungerReleased -= Release;
        }

        private void Update()
        {
            if (_isPulling)
            {
                Vector3 targetPosition = _startPosition + transform.TransformDirection(pullDirection * pullLength);

                transform.position = Vector3.MoveTowards(transform.position, targetPosition, pullSpeed * Time.deltaTime);
            }
        }

        private void Pull()
        {
            _isPulling = true;
            _rigidbody.isKinematic = true;
        }

        private void Release()
        {
            _isPulling = false;

            _rigidbody.isKinematic = false;
        }
    }
}