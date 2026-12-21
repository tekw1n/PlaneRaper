using System;
using UnityEngine;

namespace PlaneRaper
{
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class EnemyController : MonoBehaviour
    {
        const int ContactDamage = 1; // GDD 2.4

        SpriteRenderer sprite;
        BoxCollider2D box;

        EnemyDataSO data;
        int health;
        float speed;
        float startX;
        float age;
        float minY;
        Action<EnemyController> release;
        bool active;

        void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            box = GetComponent<BoxCollider2D>();
        }

        public void Init(EnemyDataSO data, Vector2 position, float minY, float speedMultiplier, Action<EnemyController> release)
        {
            this.data = data;
            this.minY = minY;
            this.release = release;
            health = data.maxHealth;
            speed = data.speed * speedMultiplier;
            startX = position.x;
            age = 0f;
            active = true;

            transform.position = position;
            sprite.sprite = data.sprite;
            box.size = data.sprite.bounds.size;
        }

        void Update()
        {
            age += Time.deltaTime;
            float x = startX;
            if (data.movement == EnemyDataSO.MovementType.Sine) x += data.sineAmplitude * Mathf.Sin(age * data.sineFrequency);
            float y = transform.position.y - speed * Time.deltaTime;

            transform.position = new Vector3(x, y, 0f);
            if (y < minY) Release();
        }

        public void TakeDamage(int amount)
        {
            if (!active) return;

            health -= amount;
            if (health <= 0) Release();
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (active && other.TryGetComponent<HealthController>(out var player)) player.TakeDamage(ContactDamage);
        }

        // Guarded so a kill and an exit in the same frame cannot return the enemy to the pool twice.
        void Release()
        {
            if (!active) return;
            active = false;
            release(this);
        }
    }
}
