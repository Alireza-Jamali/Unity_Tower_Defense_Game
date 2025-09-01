using System;
using UnityEngine;

namespace Enemy
{
    /// <summary>
    /// Movement strategy interface for different behaviors
    /// </summary>
    public interface IEnemyStraightMovement : IEnemyMovement
    {
        void Move(Transform transform, Vector3 destination);
        
        void IEnemyMovement.Move(object ob, Vector3 destination)
        {
            Move((Transform)ob, destination);
        }
    }
}