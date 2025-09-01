using System.Collections.Generic;
using Enemy;
using UnityEngine;

namespace Core
{
    /// <summary>
    /// Type-safe enum pattern implementation for enemy types
    /// Combines identification and configuration in a single type
    /// </summary>
    public sealed class EnemyType
    {
        // Predefined instances act as enum values
        public static readonly EnemyType Red = new(
            name: "Red",
            damage: 7,
            health: 70,
            color: Color.red,
            new AINavigationMovement(1f),
            reward: 300
        );
        public static readonly EnemyType Green = new(
            name: "Green",
            damage: 5,
            health: 50,
            color: Color.green,
            new AINavigationMovement(2f),
            reward: 100
        );
        public static readonly EnemyType Yellow = new(
            name: "Yellow",
            damage: 5,
            health: 25,
            color: Color.yellow,
            new AINavigationMovement(3f),
            reward: 50
        );


        // Instance properties
        public string Name { get; }
        public int Damage { get; }
        public int Health { get; }
        public Color Color { get; }
        public IEnemyMovement MovementStrategy { get; }
        public int Reward { get; }

        // Private constructor ensures controlled instance creation
        private EnemyType(string name, int damage, int health, Color color,
            IEnemyMovement movementStrategy, int reward)
        {
            Name = name;
            Damage = damage;
            Health = health;
            Color = color;
            MovementStrategy = movementStrategy;
            Reward = reward;
        }
    }
}