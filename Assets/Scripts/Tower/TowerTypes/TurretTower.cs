using System;
using UnityEngine;
using Utility;

namespace Tower
{
    /// <summary>
    /// Basic weapon implementation
    /// </summary>
    public class TurretTower : TowerBehaviourBase
    {
        public TurretTower(ProjectilePool projectilePool, TowerData towerData) :
            base(projectilePool, towerData)
        {
            Debug.Log($"Turret Tower Created");
        }
        protected override void PerformFire(Projectile projectile, Vector3 direction)
        {
            projectile.PrepareTurretProjectile();
            projectile.Fire(direction);
        }

        protected override bool CanFire()
        {
            //Turret Tower custom CanFire rules
            return Time.time > lastFireTime + towerData.FireRate;
        }
    }
}