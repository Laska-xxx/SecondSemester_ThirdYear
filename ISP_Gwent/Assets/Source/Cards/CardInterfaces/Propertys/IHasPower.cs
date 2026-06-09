namespace Cards.CardInterfaces.Propertys
{
    public interface IHasPower
    {
        int PowerPoints { get; }
        void UsePowerPoints();
    }
}