using System;
using UnityEngine;

namespace PlaneRaper
{
    // Slow, readable energy shot (GDD 4.1). Keeps its direction and hands itself back on a hit or at any screen edge.
    [RequireComponent(typeof(SpriteRenderer))]
    public class EnemyBullet : MonoBehaviour
    {
        const int Damage = 1; // GDD 2.4

        [SerializeField] Sprite[] frames;

        SpriteRenderer sprite;
        Vector2 velocity;
        Rect area;
        float age;
        Action<EnemyBullet> release;
        bool active;

        void Awake() => sprite = GetComponent<SpriteRenderer>();

        /// <param name="area">The bullet lives while it is inside this rectangle.</param>
        public void Launch(Vector2 position, Vector2 target, float speed, Rect area, Action<EnemyBullet> release)
        {
            Vector2 direction = (target - position).normalized;
            if (direction == Vector2.zero) direction = Vector2.down; // a shot without a direction would never leave

            transform.position = position;
            velocity = direction * speed;
            this.area = area;
            this.release = release;
            age = 0f;
            active = true;
        }

        void Update()
        {
            age += Time.deltaTime;
            sprite.sprite = SpriteLoop.At(frames, age);
            transform.position += (Vector3)(velocity * Time.deltaTime);
            if (!area.Contains(transform.position)) Release();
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
