using UnityEngine;
using Core;
using System.Collections.Generic;

namespace Features
{
    public class Star : MonoBehaviour, IObserver
    {
        [SerializeField] private Timer timer;
        [SerializeField] private List<SpriteRenderer> starSpriteRenderers;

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
            float targetAlpha;

            if (normalizedTime < 0.25f)
            {
                float t = normalizedTime / 0.25f;
                targetAlpha = Mathf.Lerp(1f, 0.5f, t);
            }
            else if (normalizedTime < 0.5f)
            {
                float t = (normalizedTime - 0.25f) / 0.25f;
                targetAlpha = Mathf.Lerp(0.5f, 0f, t);
            }
            else if (normalizedTime < 0.75f)
            {
                float t = (normalizedTime - 0.5f) / 0.25f;
                targetAlpha = Mathf.Lerp(0f, 0.5f, t);
            }
            else
            {
                float t = (normalizedTime - 0.75f) / 0.25f;
                targetAlpha = Mathf.Lerp(0.5f, 1f, t);
            }

            foreach (var view in starSpriteRenderers)
            {
                if (view == null) 
                    continue;

                Color color = view.color;
                color.a = targetAlpha;
                view.color = color;
            }
        }
    }
}