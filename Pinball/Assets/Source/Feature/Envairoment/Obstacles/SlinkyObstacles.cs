using Feature.Balls;
using UnityEngine;

namespace Feature.Envairoment.Obstacles
{
    public class SlinkyObstacles : AObstacle
    {
        [SerializeField] private float _bounceForce = 15f;

        protected override void ProcessCollision(Ball ball, Collision collision)
        {
            Vector3 contactNormal = collision.GetContact(0).normal;

            Vector3 incomingDirection = ball.Rigidbody.linearVelocity.normalized;

            if (incomingDirection == Vector3.zero)
            {
                incomingDirection = Vector3.down;
            }

            Vector3 reflectionDirection = Vector3.Reflect(incomingDirection, contactNormal);

            ball.Rigidbody.linearVelocity = Vector3.zero;
            ball.Rigidbody.AddForce(reflectionDirection * _bounceForce, ForceMode.Impulse);
        }
    }
}