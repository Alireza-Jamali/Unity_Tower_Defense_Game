using UnityEngine;

namespace Tower
{
    [CreateAssetMenu(fileName = "Tower Data", menuName = "Tower/Create New Tower Data", order = 0)]
    public class TowerData : ScriptableObject
    {
        public int Resource;
        public float FireRate;
        public float range;
        public GameObject prefab;
    }
}