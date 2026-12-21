using System;
using UnityEngine;

namespace PlaneRaper
{
    // Straight upward bullet. Hands itself back to its pool when it hits an enemy or leaves the top of the screen.
    public class Bullet : MonoBehaviour
    {
        float speed;
        int damage;
        float maxY;
        Action<Bullet> release;
        bool active;

        public void Launch(Vector3 position, float speed, int damage, float maxY, Action<Bullet> release)
        {
            transform.position = position;
            this.speed = speed;
            this.damage = damage;
            this.maxY = maxY;
            this.release = release;
            active = true;
        }

        void Update()
        {
            transform.position += Vector3.up * (speed * Time.deltaTime);
            if (transform.position.y > maxY) Release();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!active || !other.TryGetComponent<EnemyController>(out var enemy)) return;

            enemy.TakeDamage(damage);
            Release();
        }

        // Guarded so two hits in the same physics step cannot return the bullet to the pool twice.
        void Release()
        {
            if (!active) return;
            active = false;
            release(this);
        }
    }
}
