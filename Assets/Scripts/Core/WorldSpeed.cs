using System;
using UnityEngine;

namespace PlaneRaper
{
    // GDD 3.2: a run is divided into speed levels. Each one lifts the tempo of the music and the weapon, and the speed of the background.
    public class WorldSpeed : MonoBehaviour
    {
        const float EaseSeconds = 0.4f; // game time to gain one full multiple of the starting speed
        const float BurstSeconds = 0.9f;
        const float LongestWait = 2f; // game time, so a pause does not count; a bar takes 1.6 s, so this only passes when the music does not run

        [SerializeField] GameBalanceSO balance;
        [SerializeField] WaveDirector waves;
        [SerializeField] FeverController fever;
        [SerializeField] HealthController player;
        [SerializeField] MusicPlayer music;

        int lastBar;
        float waited;
        float cruise = 1f;
        float burst;
        bool ended;

        public int Level { get; private set; }
        public float Tempo => TempoAt(balance, Level);

        /// <summary>Speed of the background, 1 at the start of a run.</summary>
        public float Multiplier => cruise + burst * balance.speedUpBurst;

        public event Action LeveledUp;

        void OnEnable() => player.Died += OnDied;
        void OnDisable() => player.Died -= OnDied;

        void OnDied() => ended = true; // the background keeps drifting, but nothing speeds up any more

        public static float TempoAt(GameBalanceSO balance, int level) => 1f + level * balance.tempoPerLevel;

        public static float CruiseAt(GameBalanceSO balance, int level, bool fever) =>
            (1f + level * balance.worldSpeedPerLevel) * (fever ? balance.feverWorldSpeed : 1f);

        void Update()
        {
            int bar = music.Bar;
            waited = !ended && waves.SpeedLevel > Level ? waited + Time.deltaTime : 0f;
            if (waited > 0f && (bar != lastBar || waited > LongestWait)) LevelUp();
            lastBar = bar;

            cruise = Mathf.MoveTowards(cruise, CruiseAt(balance, Level, fever.IsActive), Time.deltaTime / EaseSeconds);
            burst = Mathf.MoveTowards(burst, 0f, Time.deltaTime / BurstSeconds);
        }

        // On the first beat of a bar, together with the change in the music.
        void LevelUp()
        {
            Level++;
            waited = 0f;
            burst = 1f;
            music.SetSpeed(Level, Tempo);
            LeveledUp?.Invoke();
        }
    }
}
