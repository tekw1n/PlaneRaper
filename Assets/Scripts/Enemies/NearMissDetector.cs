using UnityEngine;

namespace PlaneRaper
{
    // One bullet's pass by the ship (GDD 3.7). It pays when the bullet gets away, because until then it can still hit.
    // Offsets are from the ship to the bullet, in world units.
    public class NearMissDetector
    {
        float radius;
        Bounds hitbox;
        Vector2 lastOffset;
        bool wasNear;
        bool settled; // paid, or can no longer pay

        /// <param name="hitboxSize">Sizes of both hitboxes added up: they overlap while the offset is inside.</param>
        public void Reset(float radius, Vector2 hitboxSize, Vector2 offset)
        {
            this.radius = radius;
            hitbox = new Bounds(Vector3.zero, new Vector3(hitboxSize.x, hitboxSize.y, 1f));
            lastOffset = offset;
            wasNear = settled = false;
        }

        /// <param name="isProtected">The ship cannot be hurt: without a risk there is no reward.</param>
        /// <param name="isGone">The bullet leaves the screen.</param>
        /// <returns>True once per bullet, when it has been near and no longer is.</returns>
        public bool Tick(Vector2 offset, bool isProtected, bool isGone)
        {
            bool isNear = !isGone && offset.magnitude < radius;
            if ((isProtected && (isNear || wasNear)) || Crosses(lastOffset, offset)) settled = true;

            bool escaped = wasNear && !isNear && !settled;
            settled |= escaped;
            wasNear = isNear;
            lastOffset = offset;
            return escaped;
        }

        // A fast swipe can jump through a bullet between two physics steps. That is luck, not a dodge.
        bool Crosses(Vector2 from, Vector2 to)
        {
            if (hitbox.Contains(to)) return true;
            Vector2 step = to - from;
            return step != Vector2.zero && hitbox.IntersectRay(new Ray(from, step), out float distance) && distance <= step.magnitude;
        }
    }
}
