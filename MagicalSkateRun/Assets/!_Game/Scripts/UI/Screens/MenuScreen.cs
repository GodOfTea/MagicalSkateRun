using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class MenuScreen : MonoBehaviour
    {
        public CanvasGroup canvasGroup;
        
        public Button StartGameButton;
        public Button QuitGameButton;

        public event Action GameStarted;
        
        private void OnEnable()
        {
            StartGameButton.onClick.AddListener(StartGame);
            QuitGameButton.onClick.AddListener(Application.Quit);
        }

        private void OnDisable()
        {
            StartGameButton.onClick.RemoveListener(StartGame);
            QuitGameButton.onClick.RemoveListener(Application.Quit);
        }

        private void StartGame()
        {
            GameStarted?.Invoke();
            canvasGroup.alpha = 0f;
        }
    }
}