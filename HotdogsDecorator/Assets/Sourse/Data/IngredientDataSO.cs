using UnityEngine;

[CreateAssetMenu(fileName = "NewIngredientData", menuName = "Hotdog/Ingredient Data")]
public class IngredientDataSO : ScriptableObject
{
    [field: SerializeField] public int Price { get; private set; }
    [field: SerializeField] public int Weight { get; private set; }
}
