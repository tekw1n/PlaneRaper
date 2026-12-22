using UnityEngine;
using UnityEngine.InputSystem;

namespace PlaneRaper
{
    // Single owner of Time.timeScale (slow-motion, pause). Everything here runs on unscaled time.
    public class TimeController : MonoBehaviour
    {
        [SerializeField] GameBalanceSO balance;

        SlowMoTimer slowMo;
        float scale = 1f; // eased value; a hitstop freezes time without losing it
        float hitstopLeft;
        bool paused;
        bool runEnded;

        public bool IsPaused => paused;
        public bool IsSlowMoActive => !runEnded && slowMo.IsActive;

        /// <summary>Gauge of the HUD: drains from 1 to 0 in use, then refills during the cooldown. 1 when ready.</summary>
        public float SlowMoCharge => slowMo.IsActive ? slowMo.RemainingNormalized : 1f - slowMo.CooldownNormalized;

        void Awake() => slowMo = new SlowMoTimer(balance.slowMoMaxSeconds, balance.slowMoCooldownSeconds);

        public void SetPaused(bool value)
        {
            paused = value;
            if (paused) Time.timeScale = scale = 0f;
            else slowMo.Disarm();
        }

        /// <param name="seconds">Real time.</param>
        public void Hitstop(float seconds) => hitstopLeft = seconds;

        // GDD 2.3: slow-motion only exists during a run. Time eases back to normal after death.
        public void EndRun() => runEnded = true;

        void Update()
        {
            if (paused) return; // cooldown and slow-motion do not advance while paused

            float dt = Time.unscaledDeltaTime;
            var pointer = Pointer.current;
            slowMo.Tick(pointer != null && pointer.press.isPressed, dt);

            float target = IsSlowMoActive ? balance.slowMoTimeScale : 1f;
            float speed = (1f - balance.slowMoTimeScale) / balance.slowMoTransitionSeconds;
            scale = Mathf.MoveTowards(scale, target, speed * dt);
            hitstopLeft -= dt;
            Time.timeScale = hitstopLeft > 0f ? 0f : scale;
        }

        void OnDestroy() => Time.timeScale = 1f;
    }
}
