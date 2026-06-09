using Cards.CardInterfaces;
using Cards.CardInterfaces.Abilities;

namespace Cards.Components.AbilityComponents
{
    public class BerserkAbility : SpecialAbilityComponent, IBerserk
    {
        public override SpecialAbilityType AbilityType => SpecialAbilityType.Berserk;
    }
}