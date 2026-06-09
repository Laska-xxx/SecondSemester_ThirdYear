using Cards.CardInterfaces;
using Cards.CardInterfaces.Abilities;

namespace Cards.Components.AbilityComponents
{
    public class SpyAbility : SpecialAbilityComponent, ISpy
    {
        public override SpecialAbilityType AbilityType => SpecialAbilityType.Spy;
    }
}