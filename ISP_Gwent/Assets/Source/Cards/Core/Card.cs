using Cards.CardInterfaces.Propertys;
using Cards.CardInterfaces.Row;
using System.Collections.Generic;
using System.Linq;

namespace Cards.Core
{
    public class Card
    {
        private List<object> _components;

        public CardData Data { get; }
        public IReadOnlyList<object> Components => _components;

        public Card(CardData data, IEnumerable<object> components)
        {
            Data = data;
            _components = components.ToList();
        }

        public bool TryGetComponent<T>(out T component) where T : class
        {
            foreach (var c in _components)
            {
                if (c is T t)
                {
                    component = t;
                    return true;
                }
            }

            component = null;
            return false;
        }

        public void Apply()
        {
            if (TryGetComponent<IHasPower>(out var pp))
                pp.UsePowerPoints();

            if (TryGetComponent<IHasSpecialAbility>(out var sa))
                sa.UseAbility();

            if (TryGetComponent<IWeatherCard>(out var weather))
                weather.UseWeatherEffect();

            if (TryGetComponent<ILeaderCard>(out var ult))
                ult.UseUltimate();
        }

        public override string ToString()
        {
            string power = Data.PowerPoints > 0 ? $"; очки силы: {Data.PowerPoints}" : "";
            return $"Создана карта {Data.CardName}; тип размещения: {GetPlacementInfo()}{GetAbilityInfo()}{power}";
        }

        private string GetPlacementInfo()
        {
            if (Data.IsLeader)
                return "лидерская карта";

            if (TryGetComponent<IArcher>(out _)) 
                return "дальний бой";

            if (TryGetComponent<IMeleeFighter>(out _)) 
                return "ближний бой";

            if (TryGetComponent<ISiegeWeapon>(out _)) 
                return "осада";

            return "нет";
        }

        private string GetAbilityInfo()
        {
            if (Data.IsLeader)
                return $"; ульта: {Data.UltimateName}";

            if (Data.IsWeather)
                return $"; погодный эффект: {Data.WeatherEffectName}";

            if (TryGetComponent<IHasSpecialAbility>(out var sa))
                return $"; специальная способность: {sa.AbilityType}";

            return "";
        }
    }
}