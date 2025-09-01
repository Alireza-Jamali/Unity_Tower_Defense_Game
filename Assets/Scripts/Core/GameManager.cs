using System;
using Services;
using UI;
using UnityEngine;

namespace Core
{
    /// <summary>
    /// Is placed on Game Manager Game Object
    /// </summary>
    public class GameManager : Singleton<GameManager>
    {
        private IGameState _currentState;
        UIElements _UIElements;

        public static Action OnRestart;

        protected override void Awake()
        {
            base.Awake();
            _UIElements = FindObjectOfType<UIElements>();
            InitializeServices();
        }

        private void InitializeServices()
        {
            ServiceLocator.Register<IWaveManager>(new BasicWaveManager());
            ServiceLocator.Register<IUIManager>(new DefaultUIManager(_UIElements));
        }

        /// <summary>
        /// Is placed on Start Game Button
        /// </summary>
        public void StartGame()
        {
            SetState(new PlayingState());
            _UIElements.menu.SetActive(false);
            _UIElements.health.SetActive(true);
            _UIElements.towers.SetActive(true);
            _UIElements.resource.SetActive(true);
        }

        public void ReturnToMenu()
        {
            SetState(new MainMenuState());
        }

        public void SetState(IGameState newState)
        {
            _currentState?.Exit();
            _currentState = newState;
            _currentState.Enter();
        }
        public void RestartGame()
        {
            ServiceLocator.Get<IUIManager>().HideGameOver();
            ServiceLocator.Get<IUIManager>().HideYouWon();
            OnRestart?.Invoke();
            ServiceLocator.Get<IWaveManager>().Restart();
        }
    }
}