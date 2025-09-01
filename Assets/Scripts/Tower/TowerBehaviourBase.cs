using System;
using UnityEngine;
using Utility;

namespace Tower
{
    /// <summary>
    /// Base Tower class using Template Method pattern
    /// </summary>
    public abstract class TowerBehaviourBase : ITowerBehaviour
    {
        protected TowerData towerData;
        protected float lastFireTime;
        protected ProjectilePool projectilePool;

        protected TowerBehaviourBase(ProjectilePool projectilePool, TowerData towerData)
        {
            this.towerData = towerData;
            this.projectilePool = projectilePool;
        }

        public void Fire(Vector3 towerPosition, Vector3 direction)
        {
            PerformFire(projectilePool.Get(towerPosition), direction);
            PostFire();
        }



        protected abstract void PerformFire(Projectile projectile, Vector3 direction);

        protected void PostFire()
        {
            lastFireTime = Time.time;
        }
        
        public GameObject GetTowerPrefab() => towerData.prefab;
        protected virtual bool CanFire()
        {
            return Time.time > lastFireTime + towerData.FireRate;
        }

        public TowerData GetTowerData() => towerData;
    }
}