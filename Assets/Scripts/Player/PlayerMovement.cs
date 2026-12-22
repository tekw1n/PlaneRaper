using UnityEngine;
using UnityEngine.InputSystem;

namespace PlaneRaper
{
    // GDD 2.1: 1:1 relative drag. The ship follows the pointer delta; it never teleports under the finger.
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] TimeController time;
        [SerializeField, Min(0f)] float padding = 0.5f; // world units kept free at the screen edges

        Camera cam;

        void Awake() => cam = Camera.main;

        void Update()
        {
            if (time.IsPaused) return; // dragging does not depend on game time

            var pointer = Pointer.current; // mouse in the editor, touchscreen on device
            if (pointer == null || !pointer.press.isPressed) return;

            // Pixel delta -> world units, so a finger moves the ship the same physical distance on any resolution.
            float worldPerPixel = 2f * cam.orthographicSize / Screen.height;
            transform.position = ApplyDelta(transform.position, pointer.delta.ReadValue(), worldPerPixel, VisibleBounds());
        }

        Rect VisibleBounds()
        {
            float halfHeight = cam.orthographicSize - padding;
            float halfWidth = cam.orthographicSize * cam.aspect - padding;
            Vector2 center = cam.transform.position;
            return new Rect(center.x - halfWidth, center.y - halfHeight, 2f * halfWidth, 2f * halfHeight);
        }

        public static Vector2 ApplyDelta(Vector2 position, Vector2 deltaPixels, float worldPerPixel, Rect bounds)
        {
            Vector2 next = position + deltaPixels * worldPerPixel;
            return new Vector2(Mathf.Clamp(next.x, bounds.xMin, bounds.xMax), Mathf.Clamp(next.y, bounds.yMin, bounds.yMax));
        }
    }
}
