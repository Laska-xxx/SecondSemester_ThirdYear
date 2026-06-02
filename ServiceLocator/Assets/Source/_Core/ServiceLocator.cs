using System;
using System.Collections.Generic;

namespace Core
{
    public class ServiceLocator : IService
    {
        private readonly Dictionary<Type, object> _services = new();

        public void Register<T>(T service)
        {
            _services[typeof(T)] = service;
        }

        public T GetService<T>()
        {
            if (_services.TryGetValue(typeof(T), out var service))
                return (T)service;

            throw new Exception($"Service {{{typeof(T)}}} isn`t registered");
        }
    }
}