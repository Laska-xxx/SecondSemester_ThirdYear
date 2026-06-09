using Cards.CardInterfaces;
using Cards.CardInterfaces.Abilities;

namespace Cards.Components.AbilityComponents
{
    public class MardremAbility : SpecialAbilityComponent, IMardrem
    {
        public override SpecialAbilityType AbilityType => SpecialAbilityType.Mardrem;
    }
}