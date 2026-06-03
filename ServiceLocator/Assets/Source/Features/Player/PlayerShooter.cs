using Core;
using UnityEngine;
using Zenject;

namespace Features.Player
{
    public class PlayerShooter : MonoBehaviour
    {
        [SerializeField] private Transform firePoint;
        [SerializeField] private float detectRadius = 5f;
        [SerializeField] private LayerMask obstacleLayer;

        private BulletPool _bulletPool;
        private InputListener _inputListener;

        [Inject]
        public void Init(BulletPool bulletPool, InputListener inputReader)
        {
            _bulletPool = bulletPool;
            _inputListener = inputReader;
        }

        private void OnEnable()
        {
            _inputListener.OnShootAction += Shoot;
        }

        private void OnDisable()
        {
            _inputListener.OnShootAction -= Shoot;
        }

        private void Shoot()
        {
            var bullet = _bulletPool.Spawn();
            bullet.transform.position = firePoint.position;
            bullet.transform.rotation = firePoint.rotation;

            Collider2D hit = Physics2D.OverlapCircle(transform.position, detectRadius, obstacleLayer);
            Transform target = hit != null ? hit.transform : null;

            bullet.Fire(target);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, detectRadius);
        }
    }
}