namespace PlaneRaper
{
    // GDD 3.3 / 3.4: score, credits and combo of one run. Pure logic, driven with game time by ComboManager.
    public class RunScore
    {
        readonly GameBalanceSO balance;
        float comboLeft;
        bool ended;

        public RunScore(GameBalanceSO balance) => this.balance = balance;

        public int Score { get; private set; }
        public int Credits { get; private set; }
        public int Combo { get; private set; }
        public int BestCombo { get; private set; }
        public int Kills { get; private set; }
        public int NearMisses { get; private set; }

        /// <summary>1 right after a kill, 0 without a combo.</summary>
        public float ComboTimeNormalized => Combo > 0 ? comboLeft / balance.comboWindowSeconds : 0f;

        // The kill counts first, so the kill that reaches a threshold already earns its bonus. Credits get no combo bonus.
        /// <param name="multiplier">Fever factor (GDD 3.5), applied last to everything this kill earns.</param>
        /// <returns>False when the run is over and the kill does not count.</returns>
        public bool AddKill(int score, int credits, int multiplier = 1)
        {
            if (ended) return false;

            Kills++;
            Combo++;
            if (Combo > BestCombo) BestCombo = Combo;
            comboLeft = balance.comboWindowSeconds;
            Score += multiplier * (score * (100 + ScoreBonusPercent(Combo)) / 100);
            if (Combo == balance.cosmicCombo) Score += multiplier * balance.cosmicScoreBonus;
            Credits += multiplier * credits;
            return true;
        }

        // GDD 3.7: a flat bonus that leaves the combo and its timer alone.
        /// <returns>False when the run is over and the near miss does not count.</returns>
        public bool AddNearMiss()
        {
            if (ended) return false;

            NearMisses++;
            Score += balance.nearMissScore;
            return true;
        }

        public void BreakCombo()
        {
            Combo = 0;
            comboLeft = 0f;
        }

        // Bullets still in flight after death must not score.
        public void End() => ended = true;

        public void Tick(float deltaTime)
        {
            comboLeft -= deltaTime;
            if (comboLeft <= 0f) BreakCombo();
        }

        // The highest reached step wins; steps never add up.
        int ScoreBonusPercent(int combo)
        {
            int percent = 0;
            foreach (var step in balance.comboBonuses)
                if (combo >= step.combo && step.scorePercent > percent) percent = step.scorePercent;
            return percent;
        }
    }
}
