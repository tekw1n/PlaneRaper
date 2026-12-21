using System;
using UnityEngine;

namespace PlaneRaper
{
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class EnemyController : MonoBehaviour
    {
        const int ContactDamage = 1; // GDD 2.4
        const float HitFlashSeconds = 0.05f; // GDD 3.8

        SpriteRenderer sprite;
        BoxCollider2D box;

        EnemyDataSO data;
        int health;
        float speed;
        float startX;
        float swayDirection;
        float age;
        float flashLeft;
        float minY;
        float holdY;
        readonly HoldTimer hold = new HoldTimer();
        Action<EnemyController> release;
        bool active;

        public EnemyDataSO Data => data;

        // Raised on a kill only, not when the enemy leaves the screen.
        public event Action<EnemyController> Killed;
        public event Action<EnemyController> Fired;

        void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            box = GetComponent<BoxCollider2D>();
        }

        public void Init(EnemyDataSO data, Vector2 position, float minY, float holdY, float speedMultiplier, Action<EnemyController> release)
        {
            this.data = data;
            this.minY = minY;
            this.holdY = holdY;
            this.release = release;
            health = data.maxHealth;
            speed = data.speed * speedMultiplier;
            startX = position.x;
            swayDirection = position.x > 0f ? -1f : 1f; // sway inward first, so mirrored pairs close in on each other
            age = 0f;
            flashLeft = 0f;
            hold.Reset(data.holdSeconds, data.shotsPerHold);
            active = true;

            transform.position = position;
            sprite.sprite = data.frames[0];
            box.size = data.hitboxSize;
        }

        void Update()
        {
            age += Time.deltaTime;
            float x = startX;
            if (data.movement == EnemyDataSO.MovementType.Sine) x += swayDirection * data.sineAmplitude * Mathf.Sin(age * data.sineFrequency);
            float y = transform.position.y;
            bool holding = data.movement == EnemyDataSO.MovementType.Hold && y <= holdY && hold.IsHolding;
            if (!holding) y -= speed * Time.deltaTime;

            transform.position = new Vector3(x, y, 0f);
            flashLeft -= Time.deltaTime;
            sprite.sprite = flashLeft > 0f ? data.hitSprite : SpriteLoop.At(holding ? data.holdFrames : data.frames, age);
            if (holding && hold.Tick(Time.deltaTime)) Fired?.Invoke(this);
            if (y < minY) Release();
        }

        public void TakeDamage(int amount)
        {
            if (!active) return;

            health -= amount;
            flashLeft = HitFlashSeconds;
            if (health > 0) return;
            Killed?.Invoke(this);
            Release();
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
