using Tower;
using UI;
using UnityEngine;

namespace Core
{
    /// <summary>
    /// Is placed on UI Manager
    /// Default implementation of IUIManager
    /// </summary>
    public class DefaultUIManager : IUIManager
    {
        private GameObject _menu;
        private GameObject _gameOverScreen;
        private GameObject _youWonScreen;
        private GameObject _playerHealthBar;
        private GameObject _towerButtons;
        public DefaultUIManager(UIElements uiElements)
        {
            _menu = uiElements.menu;
            _gameOverScreen = uiElements.gameOverUI;
            _youWonScreen = uiElements.youWon;
            _playerHealthBar = uiElements.health;
            _towerButtons = uiElements.towers;
        }
        public void ShowMainMenu() => _menu.SetActive(true);
        public void HideMainMenu() => _menu.SetActive(false);
        public void ShowGameOver() => _gameOverScreen.SetActive(true);
        public void HideGameOver() => _gameOverScreen.SetActive(false);
        public void HideYouWon() => _youWonScreen.SetActive(false);
        public void ShowYouWon() => _youWonScreen.SetActive(true);
    }
}
