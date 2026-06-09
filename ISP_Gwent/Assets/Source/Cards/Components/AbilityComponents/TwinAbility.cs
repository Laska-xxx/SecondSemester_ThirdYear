using Cards.CardInterfaces;
using Cards.CardInterfaces.Abilities;

namespace Cards.Components.AbilityComponents
{
    public class TwinAbility : SpecialAbilityComponent, ITwin
    {
        public override SpecialAbilityType AbilityType => SpecialAbilityType.Twin;
    }
}