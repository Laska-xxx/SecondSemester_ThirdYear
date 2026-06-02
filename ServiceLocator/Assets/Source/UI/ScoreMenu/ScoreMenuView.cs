using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.ScoreMenu
{
    public class ScoreMenuView : MonoBehaviour
    {
        [SerializeField] private Button closeButton;
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private Button collectButton;
        [field: SerializeField] public Image Background { get; private set; }

        public event Action OnCloseClicked;
        public event Action OnCollectClicked;

        private void Awake()
        {
            closeButton.onClick.AddListener(OnClose);
            collectButton.onClick.AddListener(OnCollect);
        }

        private void OnDestroy()
        {
            closeButton.onClick.RemoveAllListeners();
            collectButton.onClick.RemoveAllListeners();
        }

        private void OnClose()
        {
            OnCloseClicked?.Invoke();
        }

        private void OnCollect()
        {
            OnCollectClicked?.Invoke();
        }

        public void UpdateScoreText(int score)
        {
            scoreText.text = score.ToString();
        }
    }

}