using UnityEngine;

namespace PlaneRaper
{
    // Frame lookup shared by the looping animations.
    public static class SpriteLoop
    {
        const float FrameSeconds = 0.05f;

        public static Sprite At(Sprite[] frames, float seconds, float frameSeconds = FrameSeconds) =>
            frames[(int)(seconds / frameSeconds) % frames.Length];
    }
}
