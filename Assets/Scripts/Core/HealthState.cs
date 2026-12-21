using UnityEngine;

namespace PlaneRaper
{
    // GDD 2.4: lose health on a hit, then ignore further hits during a short invulnerability window.
    public class HealthState
    {
        readonly float invulnerabilitySeconds;
        float invulnerableLeft;

        public HealthState(int startHealth, float invulnerabilitySeconds)
        {
            Current = startHealth;
            this.invulnerabilitySeconds = invulnerabilitySeconds;
        }

        public int Current { get; private set; }
        public bool IsDead => Current <= 0;
        public bool IsInvulnerable => invulnerableLeft > 0f;

        /// <returns>True when the hit landed.</returns>
        public bool TryDamage(int amount)
        {
            if (IsDead || IsInvulnerable) return false;

            Current = Mathf.Max(0, Current - amount);
            invulnerableLeft = invulnerabilitySeconds;
            return true;
        }

        public void Tick(float deltaTime) => invulnerableLeft = Mathf.Max(0f, invulnerableLeft - deltaTime);
    }
}
