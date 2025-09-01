using System;
using System.Collections;

namespace Services
{
    /// <summary>
    /// Wave management contract using Strategy pattern
    /// </summary>
    public interface IWaveManager
    {
        void StartWave();
        void StopWave();
        void Restart();
        IEnumerator RandomDelayWaveCreator(Action action);
        int Waves { get; }
        
        event Action OnWaveStarted;
        event Action OnWaveCompleted;
    }
}