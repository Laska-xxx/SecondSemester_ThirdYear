using Resource;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.RemoveMenu
{
    public class RemoveMenuView : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown dropdown;
        [SerializeField] private TMP_InputField inputField;
        [SerializeField] private Button removeButton;

        public event Action<ResourceType, int> RemoveClicked;

        private void Awake()
        {
            removeButton.onClick.AddListener(OnRemoveSubmit);
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void InitDropdown()
        {
            dropdown.ClearOptions();
            var names = Enum.GetValues(typeof(ResourceType));

            foreach (var name in names)
            {
                dropdown.options.Add(new TMP_Dropdown.OptionData(name.ToString()));
            }

            dropdown.RefreshShownValue();
        }

        public void ResetInputs()
        {
            dropdown.value = 0;
            inputField.text = string.Empty;
        }

        private void OnRemoveSubmit()
        {
            ResourceType selectedType = (ResourceType)dropdown.value;
            int.TryParse(inputField.text, out int amount);
            RemoveClicked?.Invoke(selectedType, amount);
        }
    }
}