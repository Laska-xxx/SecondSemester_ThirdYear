using Cards.CardInterfaces;
using Cards.Components.AbilityComponents;
using Cards.Components.RowComponents;
using Cards.Core;
using System.Collections.Generic;
using UnityEngine;

namespace Cards.Factory
{
    public class CardFactory
    {
        private SpecialAbilityFactory _abilityFactory;

        public CardFactory(SpecialAbilityFactory abilityFactory)
        {
            _abilityFactory = abilityFactory;
        }

        public Card Create(CardData data)
        {
            var components = new List<object>();

            if (!data.IsLeader)
            {
                switch (data.RowType)
                {
                    case RowType.Archer: 
                        components.Add(new ArcherPlacement()); 
                        break;
                    case RowType.Melee: 
                        components.Add(new MeleePlacement()); 
                        break;
                    case RowType.Siege: 
                        components.Add(new SiegePlacement()); 
                        break;
                    default: 
                        Debug.LogWarning($"Неизвестный ряд у {data.CardName}"); 
                        break;
                }
            }

            if (data.IsLeader)
                components.Add(new LeaderAbility(data));

            if (data.IsWeather)
                components.Add(new WeatherEffect(data));

            if (data.PowerPoints > 0)
                components.Add(new PowerPointsComponent(data.PowerPoints));

            var ability = _abilityFactory.Create(data.SpecialAbilityType);

            if (ability != null)
                components.Add(ability);

            if (data.IsRare)
                components.Add(new RareMarker());

            return new Card(data, components);
        }
    }
}