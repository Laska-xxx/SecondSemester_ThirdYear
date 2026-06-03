using System.Collections.Generic;
using UnityEngine;

namespace Features
{
    public class BrokenObstacle : MonoBehaviour
    {
        [SerializeField] private float _lifeTime = 3f;
        [SerializeField] private List<Rigidbody2D> pieces;

        private void Start()
        {
            Explode();
        }

        public void Explode()
        {
            Vector3 center = transform.position;

            foreach (Rigidbody2D rb in pieces)
            {
                Vector2 direction = (rb.transform.position - center).normalized;

                if (direction == Vector2.zero)
                {
                    direction = Random.insideUnitCircle.normalized;
                }

                float force = Random.Range(4, 8);
                rb.linearVelocity = direction * force;

                float randomTorque = Random.Range(-300, 300);
                rb.angularVelocity = randomTorque;
            }

            Destroy(gameObject, _lifeTime);
        }
    }
}