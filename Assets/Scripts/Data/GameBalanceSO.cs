using UnityEngine;

namespace PlaneRaper
{
    // Central tuning values from GDD 2.2, 2.3, 2.4, 3.3 and 3.5. All are starting values to be tuned in playtests.
    [CreateAssetMenu(menuName = "PlaneRaper/Game Balance", fileName = "GameBalance")]
    public class GameBalanceSO : ScriptableObject
    {
        [Header("Health")]
        [Min(1)] public int startHealth = 3;
        [Min(1)] public int maxHealth = 5;
        [Min(0f)] public float invulnerabilitySeconds = 0.8f;

        [Header("Player weapon")]
        [Min(0.01f)] public float fireIntervalSeconds = 0.2f;
        [Min(0f)] public float bulletSpeed = 20f; // world units per second
        [Min(1)] public int bulletDamage = 1;

        [Header("Tactical slow-motion")]
        [Range(0.05f, 1f)] public float slowMoTimeScale = 0.25f;
        [Min(0f)] public float slowMoMaxSeconds = 1.5f; // real time, not scaled
        [Min(0.01f)] public float slowMoTransitionSeconds = 0.1f; // real time to ease into / out of slow-motion
        [Min(0f)] public float slowMoCooldownSeconds = 4f;

        [Header("Combo / Fever")]
        [Min(0f)] public float comboWindowSeconds = 2.5f;
        [Min(0f)] public float feverDurationSeconds = 6f;

        void OnValidate() => maxHealth = Mathf.Max(maxHealth, startHealth);
    }
}
