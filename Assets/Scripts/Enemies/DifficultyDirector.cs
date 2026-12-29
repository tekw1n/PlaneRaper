using System.Collections.Generic;
using UnityEngine;

namespace PlaneRaper
{
    // GDD 3.2: difficulty follows survival time, eases in smoothly and stops at the caps in GameBalanceSO.
    public class DifficultyDirector
    {
        readonly GameBalanceSO balance;
        WavePatternSO last;

        public DifficultyDirector(GameBalanceSO balance) => this.balance = balance;

        public float WaveGap(float runSeconds) => Mathf.Lerp(balance.waveGapStartSeconds, balance.waveGapEndSeconds, Ramp(runSeconds));

        public float SpeedMultiplier(float runSeconds) => Mathf.Lerp(1f, balance.maxEnemySpeedMultiplier, Ramp(runSeconds));

        /// <returns>Number of speed levels that are due by now.</returns>
        public int SpeedLevel(float runSeconds)
        {
            int level = 0;
            while (level < balance.speedLevelSeconds.Length && runSeconds >= balance.speedLevelSeconds[level]) level++;
            return level;
        }

        /// <param name="roll">Random value in 0..1.</param>
        /// <returns>An unlocked pattern other than the previous one, unless it is the only one. Null when none is unlocked.</returns>
        public WavePatternSO NextPattern(IReadOnlyList<WavePatternSO> patterns, float runSeconds, float roll)
        {
            var candidates = new List<WavePatternSO>();
            foreach (var pattern in patterns)
                if (pattern != last && pattern.minRunSeconds <= runSeconds) candidates.Add(pattern);

            if (candidates.Count > 0) last = candidates[Mathf.Min((int)(roll * candidates.Count), candidates.Count - 1)];
            return last;
        }

        float Ramp(float runSeconds) => Mathf.SmoothStep(0f, 1f, runSeconds / balance.difficultyRampSeconds);
    }
}
