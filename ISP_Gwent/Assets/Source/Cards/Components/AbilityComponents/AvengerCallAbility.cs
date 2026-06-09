using Cards.CardInterfaces;
using Cards.CardInterfaces.Abilities;

namespace Cards.Components.AbilityComponents
{
    public class AvengerCallAbility : SpecialAbilityComponent, IAvengerCall
    {
        public override SpecialAbilityType AbilityType => SpecialAbilityType.AvengerCall;
    }
}