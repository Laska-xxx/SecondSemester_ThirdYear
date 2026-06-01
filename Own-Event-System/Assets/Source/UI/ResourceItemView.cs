using Resource;
using TMPro;
using UnityEngine;

namespace UI
{
    public class ResourceItemView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI countText;

        public void SetData(ResourceType type, int count)
        {
            nameText.text = type.ToString();
            countText.text = count.ToString();
        }
    }
}