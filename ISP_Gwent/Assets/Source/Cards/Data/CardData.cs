using Cards.CardInterfaces;
using UnityEngine;

[CreateAssetMenu(fileName = "CardData", menuName = "Gwent/Card")]
public class CardData : ScriptableObject
{
    [field: SerializeField] public string CardName { get; private set; } = "Card";
    [field: SerializeField] public Sprite Icon { get; private set; }
    [field: SerializeField, TextArea] public string Description { get; private set; }

    [field: Header("Settings")]
    [field: SerializeField] public RowType RowType { get; private set; }
    [field: SerializeField] public SpecialAbilityType SpecialAbilityType { get; private set; }

    [field: Header("Flags")]
    [field: SerializeField] public bool IsRare { get; private set; }
    [field: SerializeField] public bool IsLeader { get; private set; }
    [field: SerializeField] public bool IsWeather { get; private set; }

    [field: Header("Metadata")]
    [field: SerializeField] public string UltimateName { get; private set; }
    [field: SerializeField] public string WeatherEffectName { get; private set; }
    [field: SerializeField] public int PowerPoints { get; private set; }
}
