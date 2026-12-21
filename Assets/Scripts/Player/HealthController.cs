using System;
using UnityEngine;

namespace PlaneRaper
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class HealthController : MonoBehaviour
    {
        const float BlinkInterval = 0.08f; // seconds per blink phase while invulnerable

        [SerializeField] GameBalanceSO balance;

        HealthState health;
        SpriteRenderer sprite;

        public event Action Died;

        void Awake()
        {
            health = new HealthState(balance.startHealth, balance.invulnerabilitySeconds);
            sprite = GetComponent<SpriteRenderer>();
        }

        public void TakeDamage(int amount)
        {
            if (!health.TryDamage(amount)) return;
            if (health.IsDead) Died?.Invoke();
        }

        void Update()
        {
            health.Tick(Time.deltaTime); // game time: invulnerability stretches with slow-motion
            sprite.enabled = !health.IsInvulnerable || (int)(Time.time / BlinkInterval) % 2 == 0;
        }

        // Placeholder trigger until enemies exist: Inspector gear menu in Play mode.
        [ContextMenu("Take 1 Damage")]
        void DebugDamage() => TakeDamage(1);
    }
}
