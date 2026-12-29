using UnityEngine;

namespace PlaneRaper
{
    // GDD 8.1: scrolls a tiled sprite down in game time. The renderer must be one tile taller than the view on each side.
    [RequireComponent(typeof(SpriteRenderer))]
    public class ParallaxLayer : MonoBehaviour
    {
        const float TwinkleFrameSeconds = 0.22f;

        [SerializeField] WorldSpeed world;
        [SerializeField, Min(0f)] float speed = 0.5f; // world units per second at the start of a run
        [SerializeField] Vector2 fadeIn; // optional: world speeds at which the layer appears and is fully visible
        [SerializeField] Sprite[] twinkleFrames; // optional

        SpriteRenderer sprite;
        float tileHeight;
        float startY;
        float offset;
        float alpha;

        void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            tileHeight = sprite.sprite.bounds.size.y;
            startY = transform.position.y;
            alpha = sprite.color.a;
        }

        void Update()
        {
            offset = Mathf.Repeat(offset + speed * world.Multiplier * Time.deltaTime, tileHeight); // jumping back a whole tile is invisible
            transform.position = new Vector3(transform.position.x, startY - offset, transform.position.z);
            if (fadeIn.y > fadeIn.x) sprite.color = new Color(1f, 1f, 1f, alpha * Mathf.InverseLerp(fadeIn.x, fadeIn.y, world.Multiplier));
            if (twinkleFrames.Length > 0) sprite.sprite = SpriteLoop.At(twinkleFrames, Time.time, TwinkleFrameSeconds);
        }
    }
}
