using UnityEngine;

namespace PlaneRaper
{
    // Energy shell around the ship while Fever protects it. Flickers at the end as a warning (GDD 3.5).
    [RequireComponent(typeof(SpriteRenderer))]
    public class FeverAura : MonoBehaviour
    {
        const float WarningSeconds = 1.2f;
        const float FlickerInterval = 0.1f;

        [SerializeField] FeverController fever;
        [SerializeField] Sprite[] frames;

        SpriteRenderer sprite;

        void Awake() => sprite = GetComponent<SpriteRenderer>();

        void LateUpdate()
        {
            float left = fever.SecondsLeft;
            sprite.enabled = left > WarningSeconds || (int)(left / FlickerInterval) % 2 == 1;
            sprite.sprite = SpriteLoop.At(frames, Time.time);
        }
    }
}
