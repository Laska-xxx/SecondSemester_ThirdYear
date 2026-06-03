using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [SerializeField] private GameObject brokenPrefab;

    public void DestroyObstacle()
    {
        Instantiate(brokenPrefab, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
