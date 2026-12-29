using System;
using UnityEngine;

namespace PlaneRaper
{
    // Central tuning values from GDD 2.2, 2.3, 2.4, 3.2, 3.3, 3.5, 3.7 and 8.1. All are starting values to be tuned in playtests.
    [CreateAssetMenu(menuName = "PlaneRaper/Game Balance", fileName = "GameBalance")]
    public class GameBalanceSO : ScriptableObject
    {
        [Serializable]
        public struct ComboBonus
        {
            [Min(1)] public int combo;
            [Min(0)] public int scorePercent;
        }

        [Header("Health")]
        [Min(1)] public int startHealth = 3;
        [Min(1)] public int maxHealth = 5;
        [Min(0f)] public float invulnerabilitySeconds = 0.8f;

        [Header("Player weapon")]
        [Min(0.01f)] public float fireIntervalSeconds = 0.2f;
        [Min(0f)] public float bulletSpeed = 14f; // world units per second
        [Min(1)] public int bulletDamage = 1;

        [Header("Tactical slow-motion")]
        [Range(0.05f, 1f)] public float slowMoTimeScale = 0.25f;
        [Min(0f)] public float slowMoMaxSeconds = 1.5f; // real time, not scaled
        [Min(0.01f)] public float slowMoTransitionSeconds = 0.1f; // real time to ease into / out of slow-motion
        [Min(0f)] public float slowMoCooldownSeconds = 4f;

        [Header("Difficulty")]
        [Min(0f)] public float waveGapStartSeconds = 2f; // keep below comboWindowSeconds (GDD 4.4)
        [Min(0f)] public float waveGapEndSeconds = 0.8f;
        [Min(1f)] public float maxEnemySpeedMultiplier = 1.3f;
        [Min(1f)] public float difficultyRampSeconds = 120f; // run time until the caps are reached
        [Min(1)] public int maxAliveEnemies = 20;

        [Header("Speed levels")]
        public float[] speedLevelSeconds = { 20f, 45f, 75f, 105f }; // run time at which each level is due, ascending
        [Min(0f)] public float tempoPerLevel = 0.03f; // music and fire rate together, so the weapon stays on the beat
        [Min(0f)] public float worldSpeedPerLevel = 0.6f; // background only
        [Min(1f)] public float feverWorldSpeed = 1.5f;
        [Min(0f)] public float speedUpBurst = 3f; // extra background speed right after a new level, fades out

        [Header("Enemy bullets")]
        [Min(0.1f)] public float enemyBulletSpeed = 5f; // world units per second; constant, so shots stay readable at any difficulty
        [Min(1)] public int maxEnemyBullets = 12; // shots over the cap are skipped

        [Header("Near miss")]
        [Min(0f)] public float nearMissRadius = 1f; // world units between the centres: the wing tip touches the glow of the bullet
        [Min(0)] public int nearMissScore = 50;

        [Header("Combo / Fever")]
        [Min(0.1f)] public float comboWindowSeconds = 2.5f;
        public ComboBonus[] comboBonuses = // the highest reached step applies, so the last one is the cap
        {
            new ComboBonus { combo = 10, scorePercent = 5 },
            new ComboBonus { combo = 20, scorePercent = 10 },
            new ComboBonus { combo = 30, scorePercent = 15 },
        };
        [Min(1)] public int cosmicCombo = 50;
        [Min(0)] public int cosmicScoreBonus = 2000; // once per combo chain
        [Min(0f)] public float feverDurationSeconds = 6f; // game time
        [Min(1)] public int feverPointsPerKill = 2; // the bar is full at 100
        [Min(0)] public int feverMaxComboPoints = 1; // extra points per kill, one for every 10 combo up to this cap
        [Min(0)] public int feverPointsPerNearMiss = 3;
        [Min(1)] public int feverRewardMultiplier = 2; // score and credits
        [Min(1f)] public float feverFireRateMultiplier = 2f;

        void OnValidate() => maxHealth = Mathf.Max(maxHealth, startHealth);
    }
}
