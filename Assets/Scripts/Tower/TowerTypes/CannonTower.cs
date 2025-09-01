using System;
using UnityEngine;
using UnityEngine.UI;
using Utility;

namespace Tower
{
    public class CannonTower : TowerBehaviourBase
    {
        public CannonTower(ProjectilePool projectilePool, TowerData towerData) :
            base(projectilePool, towerData)
        {
            Debug.Log($"Cannon Tower Created");
        }
        
        protected override void PerformFire(Projectile projectile, Vector3 direction)
        {
            projectile.PrepareCannonProjectile();
            projectile.Fire(direction);
        }
        
        protected override bool CanFire()
        {
            //Addition effects can affect tower ability to attack
            return Time.time > lastFireTime + towerData.FireRate;
        }
    }
}