using Cards.CardInterfaces.Propertys;
using UnityEngine;

namespace Cards.Components.AbilityComponents
{
    public class LeaderAbility : ILeaderCard
    {
        private CardData _data;

        public LeaderAbility(CardData data)
        {
            _data = data;
        }

        public string UltimateName { get { return _data.UltimateName; } }

        public void UseUltimate()
        {
            Debug.Log($"Лидер использует ульт {UltimateName}");
        }
    }
}