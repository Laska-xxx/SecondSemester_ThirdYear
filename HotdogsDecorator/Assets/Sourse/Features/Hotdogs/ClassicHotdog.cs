public class ClassicHotdog : Hotdog
{
    private readonly HotdogDataSO _data;

    public ClassicHotdog(HotdogDataSO data) : base("Классический Хот-дог")
    {
        _data = data;
    }

    public override int GetCost()
    {
        if (_data != null)
            return _data.BasePrice;
        else
            return 210;
    }

    public override int GetWeight()
    {
        if (_data != null)
            return _data.BaseWeight;
        else
            return 150;
    }
}
