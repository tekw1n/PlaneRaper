using UnityEngine;

namespace PlaneRaper
{
    // GDD 8.1: now and then a planet drifts down behind the action. One renderer is reused for all of them;
    // each planet is a material of Planet.shader, which also rotates it.
    [RequireComponent(typeof(SpriteRenderer))]
    public class DriftingPlanet : MonoBehaviour
    {
        static readonly int SizeId = Shader.PropertyToID("_Size"); // art pixels

        [SerializeField] WorldSpeed world;
        [SerializeField] Material[] planets;
        [SerializeField, Min(0f)] float speed = 1f; // world units per second at the start of a run
        [SerializeField, Min(0f)] float minGapSeconds = 3f;
        [SerializeField, Min(0f)] float maxGapSeconds = 10f;

        SpriteRenderer sprite;
        Camera cam;
        int current;
        float gapLeft;

        void Awake()
        {
            sprite = GetComponent<SpriteRenderer>();
            cam = Camera.main;
            current = Random.Range(0, planets.Length);
            sprite.enabled = false;
            gapLeft = minGapSeconds;
        }

        void Update()
        {
            if (!sprite.enabled)
            {
                gapLeft -= Time.deltaTime;
                if (gapLeft <= 0f) Enter();
                return;
            }

            transform.position += Vector3.down * (speed * world.Multiplier * Time.deltaTime);
            if (sprite.bounds.max.y > cam.transform.position.y - cam.orthographicSize) return;

            sprite.enabled = false;
            gapLeft = Random.Range(minGapSeconds, maxGapSeconds);
        }

        void Enter()
        {
            current = (current + Random.Range(1, planets.Length)) % planets.Length; // never the same planet twice in a row
            sprite.sharedMaterial = planets[current];

            // The surface texture is not square; stretch it to the square the shader draws in.
            Vector2 texture = sprite.sprite.bounds.size;
            float size = planets[current].GetFloat(SizeId) / sprite.sprite.pixelsPerUnit;
            transform.localScale = new Vector3(size / texture.x, size / texture.y, 1f);

            Vector2 center = cam.transform.position;
            float halfWidth = cam.orthographicSize * cam.aspect;
            transform.position = new Vector2(center.x + Random.Range(-halfWidth, halfWidth), center.y + cam.orthographicSize + size / 2f);
            sprite.enabled = true;
        }
    }
}
