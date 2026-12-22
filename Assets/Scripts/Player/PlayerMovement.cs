using UnityEngine;
using UnityEngine.InputSystem;

namespace PlaneRaper
{
    // GDD 2.1: 1:1 relative drag. The ship follows the pointer delta; it never teleports under the finger.
    // A touch that covers the ship slides it out in front of the finger.
    public class PlayerMovement : MonoBehaviour
    {
        const float LeadDistance = 2.5f; // world units from the finger up to the ship, about 14 mm on a phone
        const float CoverRadius = 1.5f; // world units beside and below the finger that a thumb hides
        const float LeadSpeed = 12.5f; // world units per real second: the full lead takes 0.2 s

        [SerializeField] TimeController time;
        [SerializeField, Min(0f)] float padding = 0.5f; // world units kept free at the screen edges

        Camera cam;
        bool wasPressed; // own flag, so a finger still down from the retry tap or a pause counts as a new touch
        float leadLeft;

        void Awake() => cam = Camera.main;

        void Update()
        {
            var pointer = Pointer.current; // mouse in the editor, touchscreen on device
            if (time.IsPaused || pointer == null || !pointer.press.isPressed) // dragging does not depend on game time
            {
                wasPressed = false;
                return;
            }

            if (!wasPressed) leadLeft = MissingLead(transform.position, cam.ScreenToWorldPoint(pointer.position.ReadValue()));
            wasPressed = true;
            float lead = Mathf.Min(leadLeft, LeadSpeed * Time.unscaledDeltaTime);
            leadLeft -= lead;

            // Pixel delta -> world units, so a finger moves the ship the same physical distance on any resolution.
            float worldPerPixel = 2f * cam.orthographicSize / Screen.height;
            Vector2 delta = pointer.delta.ReadValue() + Vector2.up * (lead / worldPerPixel);
            transform.position = ApplyDelta(transform.position, delta, worldPerPixel, VisibleBounds());
        }

        Rect VisibleBounds()
        {
            float halfHeight = cam.orthographicSize - padding;
            float halfWidth = cam.orthographicSize * cam.aspect - padding;
            Vector2 center = cam.transform.position;
            return new Rect(center.x - halfWidth, center.y - halfHeight, 2f * halfWidth, 2f * halfHeight);
        }

        /// <returns>How far the ship has to move up to be clear of the finger; 0 when the finger does not cover it.</returns>
        public static float MissingLead(Vector2 ship, Vector2 finger)
        {
            Vector2 gap = ship - finger;
            bool covered = Mathf.Abs(gap.x) < CoverRadius && gap.y > -CoverRadius && gap.y < LeadDistance;
            return covered ? LeadDistance - gap.y : 0f;
        }

        public static Vector2 ApplyDelta(Vector2 position, Vector2 deltaPixels, float worldPerPixel, Rect bounds)
        {
            Vector2 next = position + deltaPixels * worldPerPixel;
            return new Vector2(Mathf.Clamp(next.x, bounds.xMin, bounds.xMax), Mathf.Clamp(next.y, bounds.yMin, bounds.yMax));
        }
    }
}
