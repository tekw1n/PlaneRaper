using UnityEngine;

namespace PlaneRaper
{
    // Short fading shake for big moments (GDD 3.8). The camera is only off its base position while it renders:
    // it moves in LateUpdate and is back before any other Update reads it for bounds or spawn points.
    [DefaultExecutionOrder(-100)]
    public class CameraShake : MonoBehaviour
    {
        const float Seconds = 0.3f; // real time, so the hitstop does not freeze it
        const float PixelsPerUnit = 32f;

        Vector3 basePosition;
        float left;
        float strength; // pixels at the start

        void Awake() => basePosition = transform.position;

        public void Play(float pixels)
        {
            if (left > 0f && pixels < strength * left / Seconds) return; // a small shake must not cut a big one short
            strength = pixels;
            left = Seconds;
        }

        void Update()
        {
            transform.position = basePosition;
            left -= Time.unscaledDeltaTime;
        }

        void LateUpdate()
        {
            if (left <= 0f) return;

            Vector2 pixels = Random.insideUnitCircle.normalized * (strength * left / Seconds);
            transform.position = basePosition + new Vector3(Mathf.Round(pixels.x), Mathf.Round(pixels.y)) / PixelsPerUnit;
        }
    }
}
