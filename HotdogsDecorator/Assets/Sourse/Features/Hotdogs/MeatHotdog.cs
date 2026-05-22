public class MeatHotdog : Hotdog
{
    private readonly HotdogDataSO _data;

    public MeatHotdog(HotdogDataSO data) : base("Мясной Хот-дог")
    {
        _data = data;
    }

    public override int GetCost()
    {
        if (_data != null)
            return _data.BasePrice;
        else
            return 330;
    }

    public override int GetWeight()
    {
        if (_data != null)
            return _data.BaseWeight;
        else
            return 188;
    }
}
