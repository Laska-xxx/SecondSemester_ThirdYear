using Cards.CardInterfaces;
using Cards.CardInterfaces.Abilities;

namespace Cards.Components.AbilityComponents
{
    public class MedicAbility : SpecialAbilityComponent, IMedic
    {
        public override SpecialAbilityType AbilityType => SpecialAbilityType.Medic;
    }
}