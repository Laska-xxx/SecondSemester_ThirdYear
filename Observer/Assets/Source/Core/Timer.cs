using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    public class Timer : MonoBehaviour, IObserverable
    {
        [SerializeField] private float dayDuration = 24f;

        private List<IObserver> observers = new List<IObserver>();
        private float currentTime;
        private float normalizedTime;

        private void Update()
        {
            currentTime += Time.deltaTime;
            if (currentTime >= dayDuration)
            {
                currentTime -= dayDuration;
            }

            normalizedTime = currentTime / dayDuration;
            Notify();
        }

        public void RegisterObserver(IObserver observer)
        {
            if (!observers.Contains(observer))
            {
                observers.Add(observer);
            }
        }

        public void RemoveObserver(IObserver observer)
        {
            if (observers.Contains(observer))
            {
                observers.Remove(observer);
            }
        }

        public void Notify()
        {
            foreach (var observer in observers)
            {
                observer.UpdateState(normalizedTime);
            }
        }
    }
}