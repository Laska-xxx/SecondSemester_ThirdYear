public class CaesarHotdog : Hotdog
{
    private readonly HotdogDataSO _data;

    public CaesarHotdog(HotdogDataSO data) : base("Хот-дог Цезарь")
    {
        _data = data;
    }

    public override int GetCost()
    {
        if (_data != null)
            return _data.BasePrice;
        else
            return 290;
    }

    public override int GetWeight()
    {
        if (_data != null)
            return _data.BaseWeight;
        else
            return 165;
    }
}
