using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utility;

namespace Tower
{
    /// <summary>
    /// Is placed on tower manager
    /// </summary>
    public class TowerManager : MonoBehaviour
    {
        [Header("Turret Tower")]
        [SerializeField] Text _turretTowerResource;
        [SerializeField] Image _turretTowerBtnImg;
        [SerializeField] TowerData _turretTowerData;
        
        [Header("Cannon Tower")]
        [SerializeField] Text _cannonTowerResource;
        [SerializeField] Image _cannonTowerBtnImg;
        [SerializeField] TowerData _cannonTowerData;
        
        [Header("Laser Tower")]
        [SerializeField] Text _laserTowerResource;
        [SerializeField] Image _laserTowerBtnImg;
        [SerializeField] TowerData _laserTowerData;
        
        [SerializeField] Color _selectedTowerColor;
        [SerializeField] ProjectilePool _projectilePool;

        [SerializeField] int _totalResource;
        [SerializeField] Text _resourceText;
        
        private ITowerBehaviour _selectedTower;
        private ITowerBehaviour _turretTowerBehaviour;
        private ITowerBehaviour _laserTowerBehaviour;
        private ITowerBehaviour _cannonTowerBehaviour;

        private int _currentResource;

        void Start()
        {
            GameManager.OnRestart += OnRestart;
            _currentResource = _totalResource;
            _selectedTower = null;
            _resourceText.text = $"{_currentResource}";
            _turretTowerBehaviour = new TurretTower(_projectilePool, _turretTowerData);
            _laserTowerBehaviour = new LaserTower(_projectilePool, _laserTowerData);
            _cannonTowerBehaviour = new CannonTower(_projectilePool, _cannonTowerData);
            _turretTowerResource.text = $"{_turretTowerData.Resource}";
            _cannonTowerResource.text = $"{_cannonTowerData.Resource}";
            _laserTowerResource.text = $"{_laserTowerData.Resource}";
        }

        void OnRestart()
        {
            _selectedTower = null;
            _currentResource = _totalResource;
            ReDrawUI();
        }
        public void ReDrawUI()
        {
            _resourceText.text = $"{_currentResource}";
        }

        public void SelectTurretTower()
        {
            ClearSelection();
            _turretTowerBtnImg.color = _selectedTowerColor;
            _selectedTower = _turretTowerBehaviour;
        }
        public void SelectCannonTower()
        {
            ClearSelection();
            _cannonTowerBtnImg.color = _selectedTowerColor;
            _selectedTower = _cannonTowerBehaviour;
        }
        public void SelectLaserTower()
        {
            ClearSelection();
            _laserTowerBtnImg.color = _selectedTowerColor;
            _selectedTower = _laserTowerBehaviour;
        }

        internal void ClearSelection()
        {
            _turretTowerBtnImg.color = Color.white;
            _cannonTowerBtnImg.color = Color.white;
            _laserTowerBtnImg.color = Color.white;
            _selectedTower = null;
        }
        
        public void TakeResources()
        {
            _currentResource -= ((TowerBehaviourBase)_selectedTower).GetTowerData().Resource;
            ReDrawUI();
        } 
        public void AddResources(int amount)
        {
            _currentResource += amount;
            ReDrawUI();
        }

        public float GetCurrentResource() => _currentResource;

        public bool IsTowerSelected() => _selectedTower != null;
        public GameObject GetSelectedTowerPrefab() => ((TowerBehaviourBase)_selectedTower).GetTowerPrefab();
        public ITowerBehaviour GetSelectedTower() => _selectedTower;
        public int GetSelectedTowerResource() => ((TowerBehaviourBase)_selectedTower).GetTowerData().Resource;
    }
}