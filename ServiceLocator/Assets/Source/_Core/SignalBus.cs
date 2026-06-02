using System;
using System.Collections.Generic;

namespace Core
{
    public class SignalBus
    {
        private readonly Dictionary<Type, Delegate> _signals = new();

        public void Subscribe<T>(Action<T> callback)
        {
            var type = typeof(T);

            if (_signals.ContainsKey(type))
                _signals[type] = Delegate.Combine(_signals[type], callback);
            else
                _signals[type] = callback;
        }

        public void Unsubscribe<T>(Action<T> callback)
        {
            var type = typeof(T);

            if (_signals.ContainsKey(type))
                _signals[type] = Delegate.Remove(_signals[type], callback);
        }

        public void Fire<T>(T signal)
        {
            var type = typeof(T);

            if (_signals.TryGetValue(type, out var del))
                ((Action<T>)del)?.Invoke(signal);
        }
    }
}