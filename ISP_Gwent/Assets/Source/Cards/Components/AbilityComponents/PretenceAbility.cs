using Cards.CardInterfaces;
using Cards.CardInterfaces.Abilities;

namespace Cards.Components.AbilityComponents
{
    public class PretenceAbility : SpecialAbilityComponent, IPretence
    {
        public override SpecialAbilityType AbilityType => SpecialAbilityType.Pretence;
    }
}