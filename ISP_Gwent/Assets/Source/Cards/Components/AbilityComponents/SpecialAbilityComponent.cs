using Cards.CardInterfaces;
using Cards.CardInterfaces.Propertys;
using UnityEngine;

namespace Cards.Components.AbilityComponents
{
    public abstract class SpecialAbilityComponent : IHasSpecialAbility
    {
        public abstract SpecialAbilityType AbilityType { get; }

        public virtual void UseAbility()
        {
            Debug.Log($"Карта {AbilityType.ToString()} активирована");
        }
    }
}