using Resource;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI.MainMenu
{
    public class MainMenuView : MonoBehaviour
    {
        [SerializeField] private RectTransform container;
        [SerializeField] private ResourceItemView item;
        [SerializeField] private Button resetButton;

        public event Action ResetClicked;

        private void Awake()
        {
            resetButton.onClick.AddListener(OnResetClicked);
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void Render(ResourcePool pool)
        {
            foreach (Transform child in container)
            {
                Destroy(child.gameObject);
            }

            foreach (ResourceType type in Enum.GetValues(typeof(ResourceType)))
            {
                ResourceItemView instance = Instantiate(item, container);
                instance.SetData(type, pool.GetAmount(type));
            }
        }

        private void OnResetClicked()
        {
            ResetClicked?.Invoke();
        }
    }
}