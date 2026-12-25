using UnityEngine;

namespace PlaneRaper
{
    // Short glint on the ship after a rewarded near miss (GDD 3.7).
    [RequireComponent(typeof(SpriteRenderer))]
    public class NearMissSpark : MonoBehaviour
    {
        const float FrameSeconds = 0.05f; // game time, like the other effects

        [SerializeField] ComboManager combo;
        [SerializeField] Sprite[] frames;

        SpriteRenderer sprite;
        int shown;
        float age = float.MaxValue; // nothing to play yet

        void Awake() => sprite = GetComponent<SpriteRenderer>();

        void LateUpdate()
        {
            age += Time.deltaTime;
            if (combo.Run.NearMisses != shown) age = 0f;
            shown = combo.Run.NearMisses;

            sprite.enabled = age < frames.Length * FrameSeconds;
            if (sprite.enabled) sprite.sprite = frames[(int)(age / FrameSeconds)];
        }
    }
}
