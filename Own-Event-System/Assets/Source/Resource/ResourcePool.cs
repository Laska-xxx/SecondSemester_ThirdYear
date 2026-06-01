using System;
using System.Collections.Generic;
using UnityEngine;

namespace Resource
{
    public class ResourcePool
    {
        private readonly Dictionary<ResourceType, int> _resources = new Dictionary<ResourceType, int>();

        public ResourcePool()
        {
            Clear();
        }

        public int GetAmount(ResourceType type)
        {
            return _resources.TryGetValue(type, out int value) ? value : 0;
        }

        public void AddResource(ResourceType type, int amount)
        {
            if (amount < 0) return;
            _resources[type] += amount;
        }

        public void RemoveResource(ResourceType type, int amount)
        {
            if (amount < 0) return;
            _resources[type] = Mathf.Max(0, _resources[type] - amount);
        }

        public void Clear()
        {
            foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
            {
                _resources[type] = 0;
            }
        }
    }
}