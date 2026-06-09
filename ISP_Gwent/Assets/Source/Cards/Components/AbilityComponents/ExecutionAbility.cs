using Cards.CardInterfaces;
using Cards.CardInterfaces.Abilities;

namespace Cards.Components.AbilityComponents
{
    public class ExecutionAbility : SpecialAbilityComponent, IExecution
    {
        public override SpecialAbilityType AbilityType => SpecialAbilityType.Execution;
    }
}