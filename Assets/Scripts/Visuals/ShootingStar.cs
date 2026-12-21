using UnityEngine;

namespace PlaneRaper
{
    // A streak that now and then crosses the sky from top right to bottom left and fades out.
    [RequireComponent(typeof(SpriteRenderer))]
    public class ShootingStar : MonoBehaviour
    {
        const float LifeSeconds = 0.8f;
        static readonly Vector3 Velocity = new Vector3(-13f, -13f); // world units per second, along the sprite's diagonal

        [SerializeField, Min(0f)] float minGapSeconds = 3f;
        [SerializeField, Min(0f)] float maxGapSeconds = 8f;

        SpriteRenderer sprite;
        Camera cam;
        float timeLeft;

        void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            cam = Camera.main;
            sprite.enabled = false;
            timeLeft = minGapSeconds;
        }

        void Update()
        {
            timeLeft -= Time.deltaTime;
            if (sprite.enabled)
            {
                transform.position += Velocity * Time.deltaTime;
                sprite.color = new Color(1f, 1f, 1f, Mathf.Clamp01(timeLeft / LifeSeconds) * 0.8f);
            }
            if (timeLeft > 0f) return;

            sprite.enabled = !sprite.enabled;
            timeLeft = sprite.enabled ? LifeSeconds : Random.Range(minGapSeconds, maxGapSeconds);
            if (!sprite.enabled) return;

            Vector2 center = cam.transform.position;
            float halfWidth = cam.orthographicSize * cam.aspect;
            transform.position = new Vector2(center.x + Random.Range(0f, 1.5f * halfWidth), center.y + Random.Range(0.3f, 1f) * cam.orthographicSize);
        }
    }
}
