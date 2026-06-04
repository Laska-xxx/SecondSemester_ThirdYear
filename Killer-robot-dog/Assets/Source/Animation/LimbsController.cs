using UnityEngine;

public class LimbsController : MonoBehaviour
{
    [SerializeField] private float stepLength = 1.5f;

    private float _globalPhase = 0f;
    private float _lastPosZ;

    public float GlobalPhase => _globalPhase;

    private void Start()
    {
        _lastPosZ = transform.position.z;
    }

    private void FixedUpdate()
    {
        float deltaZ = transform.position.z - _lastPosZ;
        _lastPosZ = transform.position.z;
        float phaseDelta = (deltaZ / stepLength) * Mathf.PI * 2f;
        _globalPhase -= phaseDelta;

        if (_globalPhase > Mathf.PI * 2f)
        {
            _globalPhase -= Mathf.PI * 2f;
        }

        if (_globalPhase < 0f)
        {
            _globalPhase += Mathf.PI * 2f;
        }
    }
}
