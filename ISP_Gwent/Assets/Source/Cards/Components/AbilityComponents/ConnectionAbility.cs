using Cards.CardInterfaces;
using Cards.CardInterfaces.Abilities;

namespace Cards.Components.AbilityComponents
{
    public class ConnectionAbility : SpecialAbilityComponent, IConnection
    {
        public override SpecialAbilityType AbilityType => SpecialAbilityType.Connection;
    }
}