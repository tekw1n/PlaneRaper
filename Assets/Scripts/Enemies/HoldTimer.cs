namespace PlaneRaper
{
    // Pause of a Shooter (GDD 4.1). The shots are spread evenly over the pause, so none comes at its very start or end.
    public class HoldTimer
    {
        float seconds;
        int shots;
        float elapsed;
        int fired;

        public bool IsHolding => elapsed < seconds;

        public void Reset(float seconds, int shots)
        {
            this.seconds = seconds;
            this.shots = shots;
            elapsed = 0f;
            fired = 0;
        }

        /// <returns>True when a shot is due, at most one per call.</returns>
        public bool Tick(float deltaTime)
        {
            elapsed += deltaTime;
            if (fired >= shots || elapsed < seconds * (fired + 1) / (shots + 1)) return false;
            fired++;
            return true;
        }
    }
}
