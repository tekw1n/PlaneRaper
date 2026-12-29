using UnityEngine;

namespace PlaneRaper
{
    // GDD 3.8: a light tick for a kill, a push for the big moments and a sharp double hit for damage.
    public class Haptics : MonoBehaviour
    {
        [SerializeField] WaveDirector waves;
        [SerializeField] HealthController player;
        [SerializeField] FeverController fever;
        [SerializeField] WorldSpeed speed;

        bool wasFever;
        int strongest; // of the effect that still runs
        float busyUntil; // real time

        void Awake() => Connect();

        void OnEnable()
        {
            waves.EnemyKilled += OnEnemyKilled;
            player.Damaged += OnDamaged;
            speed.LeveledUp += Push;
        }

        void OnDisable()
        {
            waves.EnemyKilled -= OnEnemyKilled;
            player.Damaged -= OnDamaged;
            speed.LeveledUp -= Push;
        }

        void OnEnemyKilled(EnemyController enemy)
        {
            if (enemy.Data.blastDamage > 0) Push();
            else Play(50, 0, 12);
        }

        void Push() => Play(150, 0, 45);

        void OnDamaged() => Play(255, 0, 50, 60, 70);

        // timings alternate between pause and pulse in milliseconds; strength runs from 0 to 255.
        // A new effect replaces the running one, so a light tick must not cut off a hit.
        void Play(int strength, params long[] timings)
        {
            if (strength < strongest && Time.unscaledTime < busyUntil) return;

            strongest = strength;
            busyUntil = Time.unscaledTime;
            var strengths = new int[timings.Length];
            for (int i = 0; i < timings.Length; i++)
            {
                busyUntil += timings[i] / 1000f;
                strengths[i] = i % 2 * strength;
            }
            Vibrate(timings, strengths);
        }

        void LateUpdate()
        {
            if (fever.IsActive && !wasFever) Push();
            wasFever = fever.IsActive;
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        const int EffectApiLevel = 26; // first Android version with VibrationEffect

        AndroidJavaObject vibrator;
        AndroidJavaClass effects;

        void Connect()
        {
            using var version = new AndroidJavaClass("android.os.Build$VERSION");
            if (version.GetStatic<int>("SDK_INT") < EffectApiLevel) return;

            using var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity = unity.GetStatic<AndroidJavaObject>("currentActivity");
            vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            effects = new AndroidJavaClass("android.os.VibrationEffect");
        }

        void Vibrate(long[] timings, int[] strengths)
        {
            if (vibrator == null)
            {
                if (timings.Length > 2) Handheld.Vibrate(); // old phones only feel damage; the call also makes Unity request the permission
                return;
            }

            using var effect = effects.CallStatic<AndroidJavaObject>("createWaveform", timings, strengths, -1);
            vibrator.Call("vibrate", effect);
        }

        void OnDestroy()
        {
            vibrator?.Dispose();
            effects?.Dispose();
        }
#else
        // shortcut: Android only, add Core Haptics when the iOS build starts
        void Connect() { }
        void Vibrate(long[] timings, int[] strengths) { }
#endif
    }
}
