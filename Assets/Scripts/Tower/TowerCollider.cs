using System;
using System.Collections;
using Enemy;
using Extensions;
using UnityEngine;
using Utility;

namespace Tower
{
    /// <summary>
    /// Is placed on each Tower, tasked with finding enemies and attacking them
    /// </summary>
    public class TowerCollider : MonoBehaviour
    {
        private SphereCollider sphereCollider;
        private ITowerBehaviour _towerBehaviour;
        private TowerData _towerData;

        void Awake()
        {
            sphereCollider = GetComponent<SphereCollider>();
        }

        public void Setup(ITowerBehaviour towerBehaviour)
        {
            _towerData = ((TowerBehaviourBase)towerBehaviour).GetTowerData();
            _towerBehaviour = towerBehaviour;
            sphereCollider.radius = _towerData.range;
        }

        void OnTriggerEnter(Collider enemy)
        {
            if (enemy.CompareTag(Tags.Enemy))
            {
                StartCoroutine(ContinuousFire(enemy.GetComponent<IEnemy>(), enemy.transform));
            }
        }

        private IEnumerator ContinuousFire(IEnemy enemy, Transform enemyPosition)
        {
            while (enemy.Health > 0 && enemyPosition)
            {
                var shootingSpawn = transform.position.ChangeY(1.9f);
                var enemyDirection = enemyPosition.position - shootingSpawn;
                _towerBehaviour.Fire(shootingSpawn, enemyDirection);
                yield return new WaitForSeconds(_towerData.FireRate);
            }
        }
    }
}