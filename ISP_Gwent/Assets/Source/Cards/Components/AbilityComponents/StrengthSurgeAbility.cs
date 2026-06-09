using Cards.CardInterfaces;
using Cards.CardInterfaces.Abilities;

namespace Cards.Components.AbilityComponents
{
    public class StrengthSurgeAbility : SpecialAbilityComponent, IStrengthSurge
    {
        public override SpecialAbilityType AbilityType => SpecialAbilityType.StrengthSurge;
    }
}