using UnityEngine;

namespace PlaneRaper
{
    // Feeds kills, hits and game time into the RunScore of the current run.
    public class ComboManager : MonoBehaviour
    {
        [SerializeField] GameBalanceSO balance;
        [SerializeField] WaveDirector waves;
        [SerializeField] HealthController player;

        public RunScore Run { get; private set; }

        void Awake() => Run = new RunScore(balance);

        void OnEnable()
        {
            waves.EnemyKilled += OnEnemyKilled;
            player.Damaged += Run.BreakCombo; // GDD 2.4
            player.Died += Run.End;
        }

        void OnDisable()
        {
            waves.EnemyKilled -= OnEnemyKilled;
            player.Damaged -= Run.BreakCombo;
            player.Died -= Run.End;
        }

        void OnEnemyKilled(EnemyDataSO enemy) => Run.AddKill(enemy.score, enemy.credits);

        void Update() => Run.Tick(Time.deltaTime); // game time, so slow-motion does not eat the combo
    }
}
