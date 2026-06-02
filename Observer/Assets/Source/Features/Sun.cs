using UnityEngine;
using Core;

namespace Features
{
    public class Sun : MonoBehaviour, IObserver
    {
        [SerializeField] private Timer timer;
        [SerializeField] private Transform sunPivot;
        [SerializeField] private float startAngle = 180f;

        private void OnEnable()
        {
            timer?.RegisterObserver(this);
        }

        private void OnDisable()
        {
            timer?.RemoveObserver(this);
        }

        public void UpdateState(float normalizedTime)
        {
            float currentAngle = startAngle - normalizedTime * 360f;
            sunPivot.rotation = Quaternion.Euler(0f, 0f, currentAngle);
        }
    }
}