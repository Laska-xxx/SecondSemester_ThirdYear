using Cards.CardInterfaces;
using Cards.Components.AbilityComponents;
using System;
using System.Collections.Generic;

namespace Cards.Factory
{
    public class SpecialAbilityFactory
    {
        private Dictionary<SpecialAbilityType, Func<SpecialAbilityComponent>> creators =
            new Dictionary<SpecialAbilityType, Func<SpecialAbilityComponent>>
            {
            { SpecialAbilityType.Spy, () => new SpyAbility() },
            { SpecialAbilityType.Medic, () => new MedicAbility() },
            { SpecialAbilityType.Connection, () => new ConnectionAbility() },
            { SpecialAbilityType.Pretence, () => new PretenceAbility() },
            { SpecialAbilityType.Twin, () => new TwinAbility() },
            { SpecialAbilityType.StrengthSurge, () => new StrengthSurgeAbility() },
            { SpecialAbilityType.Execution, () => new ExecutionAbility() },
            { SpecialAbilityType.Berserk, () => new BerserkAbility() },
            { SpecialAbilityType.Mardrem, () => new MardremAbility() },
            { SpecialAbilityType.AvengerCall, () => new AvengerCallAbility() }
            };

        public SpecialAbilityComponent Create(SpecialAbilityType type)
        {
            if (type == SpecialAbilityType.None)
                return null;

            if (creators.TryGetValue(type, out var create))
                return create();

            throw new ArgumentOutOfRangeException(nameof(type), type, "Неизвестный тип способности");
        }
    }
}