using System;
using System.Collections;
using Services;
using UnityEngine;

namespace Core
{
    public class BasicWaveManager : IWaveManager
    {
        /// <summary>
        /// number of waves in basic wave manager 
        /// </summary>
        public int Waves => 100;
        
        public event Action OnWaveStarted;
        public event Action OnWaveCompleted;

        /// <summary>
        /// Change delay time and creation action based on implementation
        /// </summary>
        /// <param name="action">Wave Creation Action</param>
        public IEnumerator RandomDelayWaveCreator(Action action)
        {
            while (true)
            {
                action?.Invoke();
                yield return new WaitForSeconds(UnityEngine.Random.Range(2, 5));
            }
        }

        public void StartWave()
        {
            OnWaveStarted?.Invoke();
        }

        public void StopWave()
        {
            OnWaveCompleted?.Invoke();
        }

        public void Restart()
        {
            StartWave();
        }
    }
}