using System;
using UnityEngine;

namespace PlaneRaper
{
    // One-shot animation in game time, so it stretches with slow-motion. Hands itself back when it ends.
    [RequireComponent(typeof(SpriteRenderer))]
    public class Explosion : MonoBehaviour
    {
        const float FrameSeconds = 0.05f;

        [SerializeField] Sprite[] frames;

        SpriteRenderer sprite;
        float age;
        Action<Explosion> release;

        void Awake() => sprite = GetComponent<SpriteRenderer>();

        public void Play(Vector3 position, Action<Explosion> release)
        {
            transform.position = position;
            this.release = release;
            age = 0f;
            sprite.sprite = frames[0];
        }

        void Update()
        {
            age += Time.deltaTime;
            int frame = (int)(age / FrameSeconds);
            if (frame < frames.Length) sprite.sprite = frames[frame];
            else release(this);
        }
    }
}
