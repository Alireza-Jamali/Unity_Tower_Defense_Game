using Core;
using Extensions;
using UnityEngine;
using Utility;

namespace Tower
{
    /// <summary>
    /// Is placed on Tower Manager
    /// </summary>
    public class TowerPlacementManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject _projectilePrefab;
        [SerializeField] private LayerMask _towerPlacementMask;
        [SerializeField] private ProjectilePool _projectilePool;
        
        [Header("Settings")]
        [SerializeField] private float _projectileSpeed = 20f;

        private Camera _mainCamera;
        TowerManager _towerManager;

        private void Awake()
        {
            _mainCamera = Camera.main;
            _towerManager = FindObjectOfType<TowerManager>();
        }

        void Start()
        {
            InputHandler.OnAction = ProcessClick;
        }

        private void ProcessClick(Vector2 screenPosition)
        {
            // Convert screen position to world position using raycast
            if (_towerManager.IsTowerSelected() && 
                TryGetWorldPosition(screenPosition, out Vector3 worldPosition) &&
                _towerManager.GetCurrentResource() >= _towerManager.GetSelectedTowerResource())
            {
                var newTower = Instantiate(_towerManager.GetSelectedTowerPrefab(), 
                    worldPosition.ChangeY(-1.2f), Quaternion.identity);
                newTower.GetComponent<TowerCollider>().Setup(_towerManager.GetSelectedTower());
                _towerManager.TakeResources();
                _towerManager.ClearSelection();
            }
        }

        private bool TryGetWorldPosition(Vector2 screenPosition, out Vector3 worldPosition)
        {
            Ray ray = _mainCamera.ScreenPointToRay(screenPosition);

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _towerPlacementMask))
            {
                worldPosition = hit.point;
                return true;
            }

            worldPosition = Vector3.zero;
            return false;
        }
    }
}