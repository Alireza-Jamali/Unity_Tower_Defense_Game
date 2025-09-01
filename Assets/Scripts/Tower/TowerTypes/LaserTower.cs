using System;
using UnityEngine;
using Utility;

namespace Tower
{
    /// <summary>
    /// Sniper weapon implementation
    /// </summary>
    public class LaserTower : TowerBehaviourBase
    {
        public LaserTower(ProjectilePool projectilePool, TowerData towerData) :
            base(projectilePool, towerData)
        {
            Debug.Log($"Laser Tower Created");
        }
        
        protected override void PerformFire(Projectile projectile, Vector3 direction)
        {
            projectile.PrepareLaserProjectile();
            projectile.Fire(direction);
        }
        
        protected override bool CanFire()
        {
            //Laser Tower custom CanFire rules
            return Time.time > lastFireTime + towerData.FireRate;
        }
    }
}