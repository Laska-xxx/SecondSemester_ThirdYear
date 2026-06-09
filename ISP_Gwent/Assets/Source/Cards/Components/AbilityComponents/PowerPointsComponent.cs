using Cards.CardInterfaces.Propertys;
using UnityEngine;

namespace Cards.Components.AbilityComponents
{
    public class PowerPointsComponent : IHasPower
    {
        public int PowerPoints { get; }

        public PowerPointsComponent(int power)
        {
            PowerPoints = power;
        }
        
        public void UsePowerPoints()
        {
            Debug.Log($"Применены очки силы: {PowerPoints}");
        }
    }
}