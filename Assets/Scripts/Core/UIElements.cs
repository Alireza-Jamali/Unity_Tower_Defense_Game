using UnityEngine;

namespace UI
{
    /// <summary>
    /// Is placed on Canvas, addressing UI elements
    /// </summary>
    public class UIElements : MonoBehaviour
    {
        [SerializeField] internal GameObject menu;
        [SerializeField] internal GameObject gameOverUI;
        [SerializeField] internal GameObject youWon;
        [SerializeField] internal GameObject health;
        [SerializeField] internal GameObject towers;
        [SerializeField] internal GameObject resource;
    }
}