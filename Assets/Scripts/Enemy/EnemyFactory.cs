using System.Collections;
using Core;
using DesignPatterns;
using Player;
using Services;
using Tower;
using UnityEngine;
using Utility;
using Random = UnityEngine.Random;

namespace Enemy
{
    /// <summary>
    /// Enemy factory implementation using Bridge pattern and Type-Safe Enum
    /// Is placed on Enemy Factory Game Object
    /// </summary>
    public class EnemyFactory : MonoBehaviour, IEnemyFactory
    {
        [SerializeField] private GameObject _enemyPrefab;
        [SerializeField] private Transform _enemySpawnPoint;
        [SerializeField] internal Transform[] patrolPoints;

        bool _gameOver;

        void Start()
        {
            ServiceLocator.Get<IWaveManager>().OnWaveStarted += HandleOnWaveStarted;
            ServiceLocator.Get<IWaveManager>().OnWaveCompleted += HandleOnWaveCompleted;
            EnemyDestination.OnGameOver += OnGameOver;
            GameManager.OnRestart += OnRestart;
        }

        private void HandleOnWaveStarted()
        {
            StartCoroutine(ServiceLocator.Get<IWaveManager>().RandomDelayWaveCreator(RandomCreate));
            StartCoroutine(CheckForRemainingEnemies());
        }
        void RandomCreate()
        {
            Create(Random.Range(0, 3) switch
            {
                1 => EnemyType.Green,
                2 => EnemyType.Yellow,
                _ => EnemyType.Red,
            }, _enemySpawnPoint.position);
        }

        void HandleOnWaveCompleted()
        {
            ServiceLocator.Get<IUIManager>().ShowYouWon();
        }

        IEnumerator CheckForRemainingEnemies()
        {
            while (GameObject.FindWithTag(Tags.Enemy))
            {
                yield return new WaitForSeconds(2);
            }

            ServiceLocator.Get<IWaveManager>().StopWave();
        }

        public IEnemy Create(EnemyType enemyType, Vector3 position)
        {
            // Instantiate from prefab
            var enemyObj = Instantiate(_enemyPrefab, position, Quaternion.identity);

            // Configure enemy
            var enemy = enemyObj.GetComponent<IEnemy>();
            if (enemy == null)
            {
                throw new MissingComponentException($"Enemy prefab missing IEnemy component");
            }

            // Initialize with type-specific properties and behavior
            enemy.Initialize(enemyType);

            return enemy;
        }
        void OnRestart()
        {
            _gameOver = false;
            foreach (var tower in FindObjectsOfType<TowerCollider>())
            {
                Destroy(tower.gameObject);
            }
        }
        void OnGameOver()
        {
            _gameOver = true;
            StopAllCoroutines();
            foreach (var enemy in FindObjectsOfType<EnemyAIController>())
            {
                Destroy(enemy.gameObject);
            }
        }
    }
}