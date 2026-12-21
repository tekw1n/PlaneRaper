using UnityEngine;

namespace PlaneRaper
{
    // GDD 8.1: scrolls a tiled sprite down in game time. The renderer must be one tile taller than the view on each side.
    [RequireComponent(typeof(SpriteRenderer))]
    public class ParallaxLayer : MonoBehaviour
    {
        const float TwinkleFrameSeconds = 0.22f;

        [SerializeField, Min(0f)] float speed = 0.5f; // world units per second
        [SerializeField] Sprite[] twinkleFrames; // optional

        SpriteRenderer sprite;
        float tileHeight;
        float startY;
        float offset;

        void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            tileHeight = sprite.sprite.bounds.size.y;
            startY = transform.position.y;
        }

        void Update()
        {
            offset = Mathf.Repeat(offset + speed * Time.deltaTime, tileHeight); // jumping back a whole tile is invisible
            transform.position = new Vector3(transform.position.x, startY - offset, transform.position.z);
            if (twinkleFrames.Length > 0) sprite.sprite = SpriteLoop.At(twinkleFrames, Time.time, TwinkleFrameSeconds);
        }
    }
}
