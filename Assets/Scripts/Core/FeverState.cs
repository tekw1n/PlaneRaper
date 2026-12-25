using UnityEngine;

namespace PlaneRaper
{
    // GDD 3.5: kills and near misses fill the bar, a full bar starts Fever. Pure logic, driven with game time by FeverController.
    public class FeverState
    {
        const int FullBar = 100; // points
        const int KillsPerComboPoint = 10;

        readonly GameBalanceSO balance;
        int points;

        public FeverState(GameBalanceSO balance) => this.balance = balance;

        public float SecondsLeft { get; private set; }
        public bool IsActive => SecondsLeft > 0f;

        /// <summary>Charge from 0 to 1, or the remaining time from 1 to 0 while Fever is active.</summary>
        public float BarNormalized => IsActive ? SecondsLeft / balance.feverDurationSeconds : (float)points / FullBar;

        // Kills during Fever do not charge the next one. A hit only costs the combo points, because it resets the combo.
        /// <returns>True when this kill starts Fever.</returns>
        public bool AddKill(int combo) =>
            Add(balance.feverPointsPerKill + Mathf.Min(combo / KillsPerComboPoint, balance.feverMaxComboPoints));

        /// <returns>True when this near miss starts Fever.</returns>
        public bool AddNearMiss() => Add(balance.feverPointsPerNearMiss);

        bool Add(int earned)
        {
            if (IsActive) return false;

            points += earned;
            if (points < FullBar) return false;

            points = 0;
            SecondsLeft = balance.feverDurationSeconds;
            return true;
        }

        public void Tick(float deltaTime) => SecondsLeft = Mathf.Max(0f, SecondsLeft - deltaTime);
    }
}
