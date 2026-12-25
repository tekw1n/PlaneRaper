using UnityEngine;

namespace PlaneRaper
{
    // Feeds kills, near misses, hits and game time into the RunScore of the current run.
    public class ComboManager : MonoBehaviour
    {
        [SerializeField] GameBalanceSO balance;
        [SerializeField] WaveDirector waves;
        [SerializeField] HealthController player;
        [SerializeField] FeverController fever;

        public RunScore Run { get; private set; }

        void Awake() => Run = new RunScore(balance);

        void OnEnable()
        {
            waves.EnemyKilled += OnEnemyKilled;
            waves.NearMissed += OnNearMissed;
            player.Damaged += Run.BreakCombo; // GDD 2.4
            player.Died += Run.End;
        }

        void OnDisable()
        {
            waves.EnemyKilled -= OnEnemyKilled;
            waves.NearMissed -= OnNearMissed;
            player.Damaged -= Run.BreakCombo;
            player.Died -= Run.End;
        }

        void OnEnemyKilled(EnemyController enemy)
        {
            int multiplier = fever.IsActive ? balance.feverRewardMultiplier : 1;
            if (Run.AddKill(enemy.Data.score, enemy.Data.credits, multiplier)) fever.AddKill(Run.Combo);
        }

        void OnNearMissed()
        {
            if (Run.AddNearMiss()) fever.AddNearMiss();
        }

        void Update() => Run.Tick(Time.deltaTime); // game time, so slow-motion does not eat the combo
    }
}
