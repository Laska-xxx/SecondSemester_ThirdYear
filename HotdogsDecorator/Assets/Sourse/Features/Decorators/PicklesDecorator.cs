public class PicklesDecorator : HotdogDecorator
{
    private readonly IngredientDataSO _ingredientData;

    public PicklesDecorator(Hotdog hotdog, IngredientDataSO data) : base(hotdog)
    {
        _ingredientData = data;
    }

    public override string GetName()
    {
        return _wrappedHotdog.GetName() + " с маринованными огурцами";
    }

    public override int GetCost()
    {
        if (_ingredientData != null)
            return _wrappedHotdog.GetCost() + _ingredientData.Price;
        else
            return _wrappedHotdog.GetCost() + 50;
    }

    public override int GetWeight()
    {
        if (_ingredientData != null)
            return _wrappedHotdog.GetWeight() + _ingredientData.Weight;
        else
            return _wrappedHotdog.GetWeight() + 20;
    }
}
