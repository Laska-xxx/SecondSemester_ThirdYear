using Cards.CardInterfaces.Propertys;
using UnityEngine;

namespace Cards.Components.AbilityComponents
{
    public class WeatherEffect : IWeatherCard
    {
        private CardData _data;

        public WeatherEffect(CardData data)
        {
            _data = data;
        }

        public string WeatherEffectName { get {return _data.WeatherEffectName; } }

        public void UseWeatherEffect()
        {
            Debug.Log($"Применён погодный эффект {WeatherEffectName}");
        }
    }
}