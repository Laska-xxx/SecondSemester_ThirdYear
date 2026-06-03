using Services.Audio;
using UnityEngine;
using Zenject;

namespace Features
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float speed = 10f;
        [SerializeField] private float lifetime = 3f;

        private MovingTarget _movingTarget;
        private IGameplayAudio _audio;
        private BulletPool _pool;

        private float _timer;
        private Transform _overrideTarget;

        [Inject]
        public void Construct(MovingTarget movingTarget, IGameplayAudio audio, BulletPool pool)
        {
            _movingTarget = movingTarget;
            _audio = audio;
            _pool = pool;
        }

        public void Fire(Transform overrideTarget = null)
        {
            _overrideTarget = overrideTarget;
            _timer = lifetime;
            _audio.PlayShootSound();
        }

        private void Update()
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0)
            {
                _pool.Despawn(this);
                return;
            }

            Vector3 targetPosition = _overrideTarget != null
                ? _overrideTarget.position
                : _movingTarget.TargetTransform.position;

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.TryGetComponent<Obstacle>(out var obstacle))
            {
                _audio.PlayHitObstacleSound();
                obstacle.DestroyObstacle();
            }

            _pool.Despawn(this);
        }
    }
}