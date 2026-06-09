namespace Cards.CardInterfaces.Propertys
{
    public interface IHasSpecialAbility
    {
        SpecialAbilityType AbilityType { get; }
        void UseAbility();
    }
}