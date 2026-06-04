using Feature.Balls;
using UnityEngine;
using Zenject;

namespace Feature.Envairoment
{
    public class DeathZone : MonoBehaviour
    {
        private BallManager _ballManager;

        [Inject]
        public void Init(BallManager ballManager)
        {
            _ballManager = ballManager;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<Ball>(out var ball))
            {
                _ballManager.RegisterBallLost();
            }
        }
    }
}