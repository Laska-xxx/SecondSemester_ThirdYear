public abstract class HotdogDecorator : Hotdog
{
    protected Hotdog _wrappedHotdog;

    public HotdogDecorator(Hotdog hotdog) : base(hotdog.GetName())
    {
        _wrappedHotdog = hotdog;
    }

    public override string GetName()
    {
        return _wrappedHotdog.GetName();
    }

    public override int GetCost()
    {
        return _wrappedHotdog.GetCost();
    }

    public override int GetWeight()
    {
        return _wrappedHotdog.GetWeight();
    }
}
