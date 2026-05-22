using UnityEngine;

[CreateAssetMenu(fileName = "NewHotdogData", menuName = "Hotdog/Hotdog Data")]
public class HotdogDataSO : ScriptableObject
{
    [field: SerializeField] public int BasePrice { get; private set; }
    [field: SerializeField] public int BaseWeight { get; private set; }
}
