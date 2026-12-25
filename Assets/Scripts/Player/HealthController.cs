using System;
using UnityEngine;

namespace PlaneRaper
{
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class HealthController : MonoBehaviour
    {
        const float BlinkInterval = 0.08f; // seconds per blink phase while invulnerable

        [SerializeField] GameBalanceSO balance;
        [SerializeField] FeverController fever;

        HealthState health;
        SpriteRenderer sprite;

        public int Health => health.Current;
        public bool IsInvulnerable => fever.IsActive || health.IsInvulnerable;
        public Vector2 HitboxSize => GetComponent<BoxCollider2D>().size;

        public event Action Damaged; // landed hits only, not the ones ignored while invulnerable
        public event Action Died;

        void Awake()
        {
            health = new HealthState(balance.startHealth, balance.invulnerabilitySeconds);
            sprite = GetComponent<SpriteRenderer>();
        }

        public void TakeDamage(int amount)
        {
            if (fever.IsActive || !health.TryDamage(amount)) return;
            Damaged?.Invoke();
            if (health.IsDead) Died?.Invoke();
        }

        void Update()
        {
            health.Tick(Time.deltaTime); // game time: invulnerability stretches with slow-motion
            // Fever has its own look, so a hit right before it must not keep blinking (GDD 3.5).
            sprite.enabled = fever.IsActive || !health.IsInvulnerable || (int)(Time.time / BlinkInterval) % 2 == 0;
        }
    }
}
