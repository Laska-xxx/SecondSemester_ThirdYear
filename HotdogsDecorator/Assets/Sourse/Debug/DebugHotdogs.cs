using UnityEngine;

public class DebugHotdogs : MonoBehaviour
{
    [Header ("Hotdogs")]
    [SerializeField] private HotdogDataSO classicData;
    [SerializeField] private HotdogDataSO caesarData;
    [SerializeField] private HotdogDataSO meatData;

    [Header("Decorators")]
    [SerializeField] private IngredientDataSO picklesData;
    [SerializeField] private IngredientDataSO sweetOnionData;

    void Start()
    {
        DebugHotdog(new ClassicHotdog(classicData));
        DebugHotdog(new CaesarHotdog(caesarData));
        DebugHotdog(new MeatHotdog(meatData));
    }

    private void DebugHotdog(Hotdog hotdog)
    {
        string mes = $"-----{hotdog.GetName()}-----";
        mes += $"\n Базовый хот-дог: {HotdogInfo(hotdog)}";
        mes += $"\n Хот-дог с огурцами: {HotdogInfo(new PicklesDecorator(hotdog, picklesData))}";
        mes += $"\n Хот-дог с луком: {HotdogInfo(new SweetOnionDecorator(hotdog, sweetOnionData))}";

        Debug.Log(mes);
    }

    private string HotdogInfo(Hotdog hotdog)
    {
        return $"{hotdog.GetName()} ({hotdog.GetWeight()}г) - {hotdog.GetCost()}р.";
    }
}
