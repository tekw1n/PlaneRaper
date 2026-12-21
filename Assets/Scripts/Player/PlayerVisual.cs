using UnityEngine;

namespace PlaneRaper
{
    // Engine loop, plus banking frames while the ship moves sideways.
    [RequireComponent(typeof(SpriteRenderer))]
    public class PlayerVisual : MonoBehaviour
    {
        const float FullTiltSpeed = 6f; // world units per second
        const float TiltPerSecond = 8f; // smooths jittery finger movement
        const float BankThreshold = 0.4f;

        [SerializeField] Sprite[] levelFrames;
        [SerializeField] Sprite[] bankLeftFrames; // flipped for right

        SpriteRenderer sprite;
        float lastX;
        float tilt; // -1 full left, 1 full right

        void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            lastX = transform.position.x;
        }

        void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return; // paused

            float speed = (transform.position.x - lastX) / Time.deltaTime;
            lastX = transform.position.x;
            tilt = Mathf.MoveTowards(tilt, Mathf.Clamp(speed / FullTiltSpeed, -1f, 1f), TiltPerSecond * Time.deltaTime);

            bool banking = Mathf.Abs(tilt) > BankThreshold;
            sprite.sprite = SpriteLoop.At(banking ? bankLeftFrames : levelFrames, Time.time);
            sprite.flipX = banking && tilt > 0f;
        }
    }
}
