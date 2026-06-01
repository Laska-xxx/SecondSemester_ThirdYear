using System.Collections.Generic;
using UnityEngine;

namespace Core.OwnEventSystem
{
    [CreateAssetMenu(fileName = "NewGameEvent", menuName = "Own Event System/Game Event")]
    public class GameEventSO : ScriptableObject, IObservable
    {
        private readonly List<IGameEventListener> _observers = new List<IGameEventListener>();

        public void RegisterObserver(IGameEventListener observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }

        public void RemoveObserver(IGameEventListener observer)
        {
            if (_observers.Contains(observer))
            {
                _observers.Remove(observer);
            }
        }

        public void Notify()
        {
            for (int i = _observers.Count - 1; i >= 0; i--)
            {
                _observers[i].OnEventRaised();
            }
        }
    }
}