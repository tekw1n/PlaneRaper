using UnityEngine;

namespace PlaneRaper
{
    // GDD 8.2: all layers play in sync from the start of the run and only their volumes change, so a switch never misses a beat.
    public class MusicPlayer : MonoBehaviour
    {
        const float StartDelay = 0.1f; // gives every layer time to load before the common start
        const float FadeSeconds = 0.08f;
        const float SlowMoPitch = 0.75f; // like a tape that is held back
        const float PitchEaseSeconds = 0.15f; // for the whole way from 1 to 0
        const float DuckDepth = 0.65f;
        const float DuckSeconds = 0.5f;
        const float EndSeconds = 1.2f; // the music runs down after death
        const int FullLevel = 1, PeakLevel = 3; // speed levels that open the next layer

        [SerializeField] TimeController time;
        [SerializeField] FeverController fever;
        [SerializeField] HealthController player;
        [SerializeField] AudioClip calm;
        [SerializeField] AudioClip full;
        [SerializeField] AudioClip peak;
        [SerializeField] AudioClip feverLayer;
        [SerializeField, Range(0f, 1f)] float volume = 0.33f;

        AudioSource[] layers;
        int level;
        int playing; // index of the audible layer
        int lastBeat;
        float slowMo = 1f;
        float duck;
        float endLeft = EndSeconds;
        bool ended, paused;

        /// <summary>Speed of the music, 1 at the start of a run.</summary>
        public float Tempo { get; private set; } = 1f;

        /// <summary>What the layers play at: the tempo, bent by slow-motion and death. Keeps other notes in tune and on the grid.</summary>
        public float Pitch => Tempo * slowMo * Mathf.Lerp(0.4f, 1f, endLeft / EndSeconds);

        double SongSeconds => (double)layers[0].timeSamples / layers[0].clip.frequency;

        /// <summary>Changes when a new bar begins. Starts over when the clip loops.</summary>
        public int Bar => BeatGrid.IndexAt(SongSeconds, BeatGrid.SixteenthsPerBar);

        void Awake()
        {
            double start = AudioSettings.dspTime + StartDelay;
            var clips = new[] { calm, full, peak, feverLayer };
            layers = new AudioSource[clips.Length];
            for (int i = 0; i < clips.Length; i++)
            {
                layers[i] = gameObject.AddComponent<AudioSource>();
                layers[i].clip = clips[i];
                layers[i].loop = true;
                layers[i].priority = 0; // never dropped for a sound effect
                layers[i].volume = i == playing ? volume : 0f;
                layers[i].PlayScheduled(start);
            }
        }

        void OnEnable() => player.Died += OnDied;
        void OnDisable() => player.Died -= OnDied;

        void OnDied() => ended = true;

        public void SetSpeed(int level, float tempo)
        {
            this.level = level;
            Tempo = tempo;
            playing = LayerFor(level, fever.IsActive); // the caller is on a bar line, waiting for the next beat would be late
        }

        /// <summary>Steps back for a moment, so a big sound effect lands harder.</summary>
        /// <param name="amount">1 for the full depth.</param>
        public void Duck(float amount = 1f) => duck = Mathf.Max(duck, amount);

        /// <returns>Position in the song, in sixteenths, of a sound that starts at this audio clock time on the grid.</returns>
        public int SixteenthAt(double dspTime) => BeatGrid.Nearest(SongSeconds + (dspTime - AudioSettings.dspTime) * Pitch);

        /// <returns>Audio clock time of the next grid line.</returns>
        public double NextTime(int sixteenths) => AudioSettings.dspTime + BeatGrid.DelayToNext(SongSeconds, sixteenths, Pitch);

        public double NextShotTime(double previous, int sixteenths) =>
            BeatGrid.NextShotTime(AudioSettings.dspTime, previous, sixteenths, SongSeconds, Pitch);

        /// <summary>0 calm, 1 full, 2 peak, 3 Fever.</summary>
        public static int LayerFor(int level, bool fever) => fever ? 3 : level >= PeakLevel ? 2 : level >= FullLevel ? 1 : 0;

        void Update()
        {
            if (time.IsPaused != paused) SetPaused(time.IsPaused);
            if (paused) return;

            float dt = Time.unscaledDeltaTime;
            int beat = BeatGrid.IndexAt(SongSeconds, BeatGrid.SixteenthsPerBeat);
            if (beat != lastBeat) playing = LayerFor(level, fever.IsActive);
            lastBeat = beat;

            if (ended) endLeft = Mathf.Max(0f, endLeft - dt);
            slowMo = Mathf.MoveTowards(slowMo, time.IsSlowMoActive ? SlowMoPitch : 1f, dt / PitchEaseSeconds);
            duck = Mathf.MoveTowards(duck, 0f, dt / DuckSeconds);

            float loudness = volume * endLeft / EndSeconds * (1f - DuckDepth * duck);
            for (int i = 0; i < layers.Length; i++)
            {
                layers[i].pitch = Pitch;
                float target = i == playing ? loudness : 0f;
                layers[i].volume = i == playing && ended ? target : Mathf.MoveTowards(layers[i].volume, target, volume * dt / FadeSeconds);
            }
        }

        void SetPaused(bool value)
        {
            paused = value;
            foreach (var layer in layers)
                if (paused) layer.Pause();
                else layer.UnPause();
        }
    }
}
