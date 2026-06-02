using TMPro;
using UnityEngine;

public class HUDView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI stateText;

    public void UpdateStateDisplay(string stateName)
    {
        if (stateText != null)
        {
            stateText.text = $"Player State: {stateName.Replace("Player", "").Replace("State", "")}";
        }
    }
}
