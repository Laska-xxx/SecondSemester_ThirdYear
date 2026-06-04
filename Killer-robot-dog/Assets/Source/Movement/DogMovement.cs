using UnityEngine;

public class DogMovement : MonoBehaviour
{
    [SerializeField] private float speed = 3f;

    private Rigidbody _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = new Vector3(0, _rb.linearVelocity.y, speed);
    }
}