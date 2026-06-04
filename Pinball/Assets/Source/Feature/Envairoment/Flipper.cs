using Core;
using Feature.Audio;
using UnityEngine;
using Zenject;

namespace Feature.Envairoment
{
    public class Flipper : MonoBehaviour
    {
        [SerializeField] private bool isLeftFlipper;

        private HingeJoint _hingeJoint;
        private JointSpring _jointSpring;
        private InputListener _inputListener;
        private AudioManager _audioManager;

        [Inject]
        public void Init(InputListener inputListener, AudioManager audioManager)
        {
            _inputListener = inputListener;
            _audioManager = audioManager;
        }

        private void Awake()
        {
            _hingeJoint = GetComponent<HingeJoint>();

            _jointSpring = _hingeJoint.spring;

            Release();
        }

        private void OnEnable()
        {
            if (isLeftFlipper)
            {
                _inputListener.OnLeftFlipperPressed += Engage;
                _inputListener.OnLeftFlipperReleased += Release;
            }
            else
            {
                _inputListener.OnRightFlipperPressed += Engage;
                _inputListener.OnRightFlipperReleased += Release;
            }
        }

        private void OnDisable()
        {
            if (isLeftFlipper)
            {
                _inputListener.OnLeftFlipperPressed -= Engage;
                _inputListener.OnLeftFlipperReleased -= Release;
            }
            else
            {
                _inputListener.OnRightFlipperPressed -= Engage;
                _inputListener.OnRightFlipperReleased -= Release;
            }
        }

        private void Engage()
        {
            _jointSpring.targetPosition = isLeftFlipper ? _hingeJoint.limits.min : _hingeJoint.limits.max;
            _hingeJoint.spring = _jointSpring;

            _audioManager.PlayFlipperSound();
        }

        private void Release()
        {
            _jointSpring.targetPosition = isLeftFlipper ? _hingeJoint.limits.max : _hingeJoint.limits.min;
            _hingeJoint.spring = _jointSpring;
        }
    }
}