using System;
using UnityEngine;

namespace PlaneRaper
{
    // Growing blast ring (GDD 3.6). Its trigger grows with the drawn ring, so each enemy is hit when the ring reaches it.
    // It is on the PlayerBullet layer: it only meets enemies, never the ship or enemy bullets.
    [RequireComponent(typeof(SpriteRenderer), typeof(CircleCollider2D))]
    public class Shockwave : MonoBehaviour
    {
        const float FrameSeconds = 0.05f; // game time, so a chain stretches with slow-motion

        [SerializeField] Sprite[] frames; // the ring grows evenly and reaches the full radius in the last frame
        [SerializeField, Min(0f)] float radius = 3f; // world units; must match the last frame

        SpriteRenderer sprite;
        CircleCollider2D ring;
        int damage;
        float maxY;
        float age;
        Action<Shockwave> release;

        void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            ring = GetComponent<CircleCollider2D>();
        }

        public void Launch(Vector2 position, int damage, float maxY, Action<Shockwave> release)
        {
            transform.position = position;
            this.damage = damage;
            this.maxY = maxY;
            this.release = release;
            age = 0f;
            Show(0);
        }

        void Update()
        {
            age += Time.deltaTime;
            int frame = (int)(age / FrameSeconds);
            if (frame < frames.Length) Show(frame);
            else release(this);
        }

        void Show(int frame)
        {
            sprite.sprite = frames[frame];
            ring.radius = radius * (frame + 1) / frames.Length;
        }

        // Like bullets, a blast cannot kill enemies before they are visible.
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent<EnemyController>(out var enemy) && enemy.transform.position.y <= maxY) enemy.TakeDamage(damage);
        }
    }
}
