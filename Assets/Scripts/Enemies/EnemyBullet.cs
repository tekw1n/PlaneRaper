using System;
using UnityEngine;

namespace PlaneRaper
{
    // Slow, readable energy shot (GDD 4.1). Keeps its direction and hands itself back on a hit or at any screen edge.
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class EnemyBullet : MonoBehaviour
    {
        const int Damage = 1; // GDD 2.4

        [SerializeField] Sprite[] frames;

        readonly NearMissDetector nearMiss = new NearMissDetector();
        SpriteRenderer sprite;
        BoxCollider2D box;
        HealthController ship;
        Vector2 velocity;
        Rect area;
        float age;
        Action<EnemyBullet> release;
        bool active;

        public event Action NearMissed; // passed close to the ship without hitting it

        Vector2 OffsetFromShip => transform.position - ship.transform.position;

        void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            box = GetComponent<BoxCollider2D>();
        }

        /// <param name="ship">Aimed at where it is now; the shot does not follow it.</param>
        /// <param name="area">The bullet lives while it is inside this rectangle.</param>
        public void Launch(Vector2 position, HealthController ship, float speed, float nearMissRadius, Rect area, Action<EnemyBullet> release)
        {
            Vector2 direction = ((Vector2)ship.transform.position - position).normalized;
            if (direction == Vector2.zero) direction = Vector2.down; // a shot without a direction would never leave

            transform.position = position;
            velocity = direction * speed;
            this.ship = ship;
            this.area = area;
            this.release = release;
            age = 0f;
            nearMiss.Reset(nearMissRadius, box.size + ship.HitboxSize, OffsetFromShip);
            active = true;
        }

        void Update()
        {
            age += Time.deltaTime;
            sprite.sprite = SpriteLoop.At(frames, age);
            transform.position += (Vector3)(velocity * Time.deltaTime);

            bool gone = !area.Contains(transform.position);
            if (nearMiss.Tick(OffsetFromShip, ship.IsInvulnerable, gone)) NearMissed?.Invoke();
            if (gone) Release();
        }

        // An invulnerable ship still absorbs the shot.
        void OnTriggerEnter2D(Collider2D other)
        {
            if (!active || !other.TryGetComponent<HealthController>(out var player)) return;

            player.TakeDamage(Damage);
            Release();
        }

        // Guarded so a hit and an exit in the same frame cannot return the bullet to the pool twice.
        void Release()
        {
            if (!active) return;
            active = false;
            release(this);
        }
    }
}
