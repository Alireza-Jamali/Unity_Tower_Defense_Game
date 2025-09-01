using UnityEngine;
using UnityEngine.AI;

namespace Enemy
{
    /// <summary>
    /// AI Navmesh movement implementation
    /// </summary>
    public class AINavigationMovement : IEnemyAIMovement
    {
        private readonly float _speed;
    
        public AINavigationMovement(float speed) => _speed = speed;
        

        public void Move(NavMeshAgent navMeshAgent, Vector3 destination)
        {
            navMeshAgent.speed = _speed;
            navMeshAgent.destination = destination;
        }
    }
}