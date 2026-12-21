using System;
using UnityEngine;

namespace PlaneRaper
{
    // GDD 4.4: one asset per formation. Movement routes come from each enemy's EnemyDataSO.
    [CreateAssetMenu(menuName = "PlaneRaper/Wave Pattern", fileName = "Wave")]
    public class WavePatternSO : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public EnemyDataSO enemy;
            [Range(-1f, 1f)] public float x; // -1 left edge, 1 right edge of the spawnable width
            [Min(0f)] public float delay; // game seconds after the wave starts
        }

        [Min(0f)] public float minRunSeconds; // the pattern is locked before this point of the run
        public Entry[] entries; // ordered by delay
    }
}
