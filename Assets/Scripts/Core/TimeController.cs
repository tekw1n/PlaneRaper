using UnityEngine;
using UnityEngine.InputSystem;

namespace PlaneRaper
{
    // Single owner of Time.timeScale (slow-motion, pause). Everything here runs on unscaled time.
    public class TimeController : MonoBehaviour
    {
        [SerializeField] GameBalanceSO balance;

        SlowMoTimer slowMo;
        bool paused;
        bool runEnded;

        public bool IsPaused => paused;
        public bool IsSlowMoActive => !runEnded && slowMo.IsActive;
        public float SlowMoCooldownNormalized => slowMo.CooldownNormalized;

        void Awake() => slowMo = new SlowMoTimer(balance.slowMoMaxSeconds, balance.slowMoCooldownSeconds);

        public void SetPaused(bool value)
        {
            paused = value;
            if (paused) Time.timeScale = 0f;
            else slowMo.Disarm();
        }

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
            Time.timeScale = Mathf.MoveTowards(Time.timeScale, target, speed * dt);
        }

        void OnDestroy() => Time.timeScale = 1f;
    }
}
