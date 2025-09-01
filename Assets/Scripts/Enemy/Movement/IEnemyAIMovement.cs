using System;
using UnityEngine;
using UnityEngine.AI;

namespace Enemy
{
    /// <summary>
    /// Movement strategy interface for different behaviors
    /// </summary>
    public interface IEnemyAIMovement : IEnemyMovement
    {
        void IEnemyMovement.Move(object ob, Vector3 destination)
        {
            Move((NavMeshAgent)ob, destination);
        }
        void Move(NavMeshAgent navMeshAgent, Vector3 destination);
    }
}