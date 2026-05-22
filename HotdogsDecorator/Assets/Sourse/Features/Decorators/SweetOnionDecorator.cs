public class SweetOnionDecorator : HotdogDecorator
{
    private readonly IngredientDataSO _ingredientData;

    public SweetOnionDecorator(Hotdog hotdog, IngredientDataSO data) : base(hotdog)
    {
        _ingredientData = data;
    }

    public override string GetName()
    {
        return _wrappedHotdog.GetName() + " со сладким луком";
    }

    public override int GetCost()
    {
        if (_ingredientData != null)
            return _wrappedHotdog.GetCost() + _ingredientData.Price;
        else
            return _wrappedHotdog.GetCost() + 30;
    }

    public override int GetWeight()
    {
        if ( _ingredientData != null)
            return _wrappedHotdog.GetWeight() + _ingredientData.Weight;
        else
            return _wrappedHotdog.GetWeight() + 10;
    }
}
