using System;
using UnityEngine;

namespace Tower
{
    /// <summary>
    /// Tower contract using Strategy pattern
    /// </summary>
    public interface ITowerBehaviour
    {
        /// <summary>Attempt to fire</summary>
        void Fire(Vector3 towerPosition, Vector3 direction);
        
    }
}