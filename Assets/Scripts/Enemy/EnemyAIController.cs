using System;
using System.Collections;
using Core;
using Player;
using Tower;
using UnityEngine;
using UnityEngine.AI;

namespace Enemy
{
    /// <summary>
    /// Enemy controller using Strategy pattern for movement
    /// Is placed on Enemy GameObject Prefab
    /// </summary>
    public class EnemyAIController : MonoBehaviour, IEnemy
    {
        // Strategy pattern for different movement types
        private IEnemyMovement _movementStrategy;
        EnemyType _enemyType;
        NavMeshAgent _navMeshAgent;
        Transform[] patrolPoints;
        

        void Awake()
        {
            _navMeshAgent = GetComponent<NavMeshAgent>();
            patrolPoints = FindObjectOfType<EnemyFactory>().patrolPoints;
        }

        /// <summary>
        /// Initialize enemy with configuration
        /// </summary>
        public void Initialize(EnemyType enemyType)
        {
            _enemyType = enemyType;
            Health = enemyType.Health;
            _movementStrategy = enemyType.MovementStrategy;
            GetComponent<Renderer>().material.color = enemyType.Color;
        }
        public EnemyType GetEnemyType()
        {
            return _enemyType;
        }

        IEnumerator Start()
        {
            foreach (var point in patrolPoints)
            {
                _movementStrategy.Move(_navMeshAgent, point.position);
                while (Vector3.Distance(transform.position, point.position) > 0.5f)
                    yield return null;
            }
        }

        public void TakeDamage(int amount)
        {
            Health -= amount;
            if (Health <= 0)
            {
                Destroy(gameObject);
                FindObjectOfType<TowerManager>().AddResources(_enemyType.Reward);
            }
        }
        public float Health { get; set; }
    }
}