using UnityEngine;
using Zenject;

namespace Feature.Balls
{
    public class Ball : MonoBehaviour
    {
        [field: SerializeField] public Rigidbody Rigidbody { get; private set; }

        public class Factory : PlaceholderFactory<Ball>
        {

        }
    }
}