using UnityEngine;

namespace PlaneRaper
{
    // Frame lookup shared by the looping ship animations.
    public static class SpriteLoop
    {
        const float FrameSeconds = 0.05f;

        public static Sprite At(Sprite[] frames, float seconds) => frames[(int)(seconds / FrameSeconds) % frames.Length];
    }
}
