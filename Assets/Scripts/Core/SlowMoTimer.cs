using UnityEngine;

namespace PlaneRaper
{
    // GDD 2.3 state machine. Pure logic, driven with real (unscaled) delta time by TimeController.
    public class SlowMoTimer
    {
        readonly float maxSeconds;
        readonly float cooldownSeconds;
        bool wasPressed;
        float activeLeft;
        float cooldownLeft;

        public SlowMoTimer(float maxSeconds, float cooldownSeconds)
        {
            this.maxSeconds = maxSeconds;
            this.cooldownSeconds = cooldownSeconds;
        }

        public bool IsActive => activeLeft > 0f;

        /// <summary>1 when it starts, 0 when it is used up or not running.</summary>
        public float RemainingNormalized => IsActive ? activeLeft / maxSeconds : 0f;

        /// <summary>1 right after use, 0 when ready.</summary>
        public float CooldownNormalized => cooldownSeconds > 0f ? cooldownLeft / cooldownSeconds : 0f;

        // Forget the last input state so a release that began before a pause cannot trigger slow-motion.
        public void Disarm() => wasPressed = false;

        public void Tick(bool pressed, float deltaTime)
        {
            if (IsActive)
            {
                activeLeft -= deltaTime;
                if (pressed || activeLeft <= 0f)
                {
                    activeLeft = 0f;
                    cooldownLeft = cooldownSeconds;
                }
            }
            else
            {
                cooldownLeft = Mathf.Max(0f, cooldownLeft - deltaTime);
                // Only a fresh lift triggers it: pressed -> released while ready.
                if (wasPressed && !pressed && cooldownLeft <= 0f) activeLeft = maxSeconds;
            }

            wasPressed = pressed;
        }
    }
}
