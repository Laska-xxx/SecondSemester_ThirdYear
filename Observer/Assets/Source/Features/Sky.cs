using UnityEngine;
using Core;

namespace Features
{
    public class Sky : MonoBehaviour, IObserver
    {
        [SerializeField] private Timer timer;
        [SerializeField] private SpriteRenderer skySpriteRenderer;

        [SerializeField] private Color nightColor;
        [SerializeField] private Color morningColor;
        [SerializeField] private Color dayColor;
        [SerializeField] private Color eveningColor;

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
            Color targetColor;

            if (normalizedTime < 0.25f)
            {
                float t = normalizedTime / 0.25f;
                targetColor = Color.Lerp(nightColor, morningColor, t);
            }
            else if (normalizedTime < 0.5f)
            {
                float t = (normalizedTime - 0.25f) / 0.25f;
                targetColor = Color.Lerp(morningColor, dayColor, t);
            }
            else if (normalizedTime < 0.75f)
            {
                float t = (normalizedTime - 0.5f) / 0.25f;
                targetColor = Color.Lerp(dayColor, eveningColor, t);
            }
            else
            {
                float t = (normalizedTime - 0.75f) / 0.25f;
                targetColor = Color.Lerp(eveningColor, nightColor, t);
            }

            skySpriteRenderer.color = targetColor;
        }
    }
}