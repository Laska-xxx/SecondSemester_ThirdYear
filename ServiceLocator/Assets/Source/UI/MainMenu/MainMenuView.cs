using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI.MainMenu
{
    public class MainMenuView : MonoBehaviour
    {
        [SerializeField] private Button openButton;

        public event Action OnOpenClicked;

        private void Awake()
        {
            openButton.onClick.AddListener(OnOpen);
        }

        private void OnDestroy()
        {
            openButton.onClick.RemoveAllListeners();
        }

        private void OnOpen()
        {
            OnOpenClicked?.Invoke();
        }

        public void SetInteractable(bool state)
        {
            openButton.interactable = state;
        }
    }
}