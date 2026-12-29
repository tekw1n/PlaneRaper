using UnityEngine;

namespace PlaneRaper
{
    // GDD 8.2: sound effects of a run. Loudness is baked into the clips by Tools/generate_sfx.py.
    // Every kind of sound has its own sources, because changing a source's pitch bends whatever it still plays.
    public class SfxPlayer : MonoBehaviour
    {
        const int KillsPerNote = 3;
        static readonly int[] ShotRiff = { 2, 1, 3, 1 }; // degrees of the chord, one per shot
        const float ExplosionPitchRange = 0.06f;
        const float KillDuck = 0.45f; // a kill makes room for its note, a big hit pushes the music all the way down
        const int ShotSixteenths = 2, FeverShotSixteenths = 1; // fire rate of the balance asset on the grid of the music
        const float GameOverDelay = 0.3f; // real time; the last hit rings out first

        [SerializeField] PlayerWeapon weapon;
        [SerializeField] HealthController player;
        [SerializeField] WaveDirector waves;
        [SerializeField] ComboManager combo;
        [SerializeField] FeverController fever;
        [SerializeField] TimeController time;
        [SerializeField] MusicPlayer music;
        [SerializeField] WorldSpeed speed;
        [SerializeField] AudioLowPassFilter muffle; // on the AudioListener
        [SerializeField] AudioClip shot;
        [SerializeField] AudioClip feverShot;
        [SerializeField] AudioClip[] explosions;
        [SerializeField] AudioClip killNote;
        [SerializeField] AudioClip shockwave;
        [SerializeField] AudioClip hurt;
        [SerializeField] AudioClip nearMiss;
        [SerializeField] AudioClip feverStart;
        [SerializeField] AudioClip speedUp;
        [SerializeField] AudioClip slowMoIn;
        [SerializeField] AudioClip slowMoOut;
        [SerializeField] AudioClip gameOver;

        AudioSource hurtVoice, nearMissVoice, jingleVoice, speedUpVoice, slowMoVoice;
        AudioSource[] shotVoices, killVoices, noteVoices, blastVoices;
        int nextShotVoice, nextKillVoice, nextNoteVoice, nextBlastVoice;
        double shotTime;
        int heardNearMisses;
        bool killed, blasted;
        bool wasFever, wasSlowMo;

        void Awake()
        {
            hurtVoice = AddVoice();
            nearMissVoice = AddVoice();
            jingleVoice = AddVoice();
            speedUpVoice = AddVoice();
            slowMoVoice = AddVoice();
            slowMoVoice.bypassListenerEffects = true; // the entry sound itself stays clear
            shotVoices = new[] { AddVoice(), AddVoice(), AddVoice() };
            noteVoices = new[] { AddVoice(), AddVoice(), AddVoice() };
            killVoices = new[] { AddVoice(), AddVoice(), AddVoice(), AddVoice() };
            blastVoices = new[] { AddVoice(), AddVoice() };
        }

        void OnEnable()
        {
            weapon.Fired += OnFired;
            waves.EnemyKilled += OnEnemyKilled;
            player.Damaged += OnDamaged;
            speed.LeveledUp += OnLeveledUp;
            player.Died += OnDied;
        }

        void OnDisable()
        {
            weapon.Fired -= OnFired;
            waves.EnemyKilled -= OnEnemyKilled;
            player.Damaged -= OnDamaged;
            speed.LeveledUp -= OnLeveledUp;
            player.Died -= OnDied;
        }

        /// <summary>The note over the explosions climbs the chord of the music with the combo, up to a cap (GDD 3.3).</summary>
        public static int DegreeFor(int combo) => Mathf.Min(combo / KillsPerNote, Harmony.Degrees - 1);

        /// <summary>The gun plays along: a riff on the chord, in Fever a fast arpeggio over its four upper notes.</summary>
        public static int ShotDegreeFor(int sixteenth, bool fever) => fever ? 2 + sixteenth % 4 : ShotRiff[sixteenth / ShotSixteenths % ShotRiff.Length];

        void OnFired()
        {
            shotTime = music.NextShotTime(shotTime, fever.IsActive ? FeverShotSixteenths : ShotSixteenths);
            PlayAt(shotTime, shotVoices[nextShotVoice++ % shotVoices.Length], fever.IsActive ? feverShot : shot,
                NotePitch(shotTime, ShotDegreeFor(music.SixteenthAt(shotTime), fever.IsActive)));
        }

        // Played in LateUpdate: the combo is up to date by then, and several kills in one frame make one sound.
        void OnEnemyKilled(EnemyController enemy)
        {
            if (enemy.Data.blastDamage > 0) blasted = true;
            else killed = true;
        }

        void OnDamaged()
        {
            Play(hurtVoice, hurt);
            music.Duck();
        }

        void OnLeveledUp() => Play(speedUpVoice, speedUp, JinglePitch(AudioSettings.dspTime)); // raised on the first beat of a bar

        void OnDied()
        {
            wasSlowMo = false; // death ends slow-motion without its exit sound
            jingleVoice.clip = gameOver;
            jingleVoice.pitch = 1f;
            jingleVoice.PlayDelayed(GameOverDelay);
        }

        void LateUpdate()
        {
            // The hit itself must not wait. Only the note over it lands on the beat, at most a tenth of a second later.
            if (killed) Play(killVoices[nextKillVoice++ % killVoices.Length], explosions[Random.Range(0, explosions.Length)], Vary(ExplosionPitchRange));
            if (killed)
            {
                music.Duck(KillDuck);
                double noteTime = music.NextTime(1);
                PlayAt(noteTime, noteVoices[nextNoteVoice++ % noteVoices.Length], killNote, NotePitch(noteTime, DegreeFor(combo.Run.Combo)));
            }
            if (blasted)
            {
                Play(blastVoices[nextBlastVoice++ % blastVoices.Length], shockwave);
                music.Duck();
            }
            killed = blasted = false;

            if (combo.Run.NearMisses != heardNearMisses) Play(nearMissVoice, nearMiss, music.Pitch);
            heardNearMisses = combo.Run.NearMisses;

            if (fever.IsActive && !wasFever)
            {
                double beat = music.NextTime(BeatGrid.SixteenthsPerBeat); // together with the Fever layer
                PlayAt(beat, jingleVoice, feverStart, JinglePitch(beat));
                music.Duck();
            }
            wasFever = fever.IsActive;

            if (time.IsSlowMoActive != wasSlowMo) Play(slowMoVoice, time.IsSlowMoActive ? slowMoIn : slowMoOut);
            wasSlowMo = time.IsSlowMoActive;
            muffle.enabled = wasSlowMo; // GDD 2.3
        }

        // Tempo and slow-motion bend the pitch of the music, so every note follows it.
        float NotePitch(double dspTime, int degree) => Harmony.PitchFor(music.SixteenthAt(dspTime), degree) * music.Pitch;
        float JinglePitch(double dspTime) => Harmony.JinglePitchFor(music.SixteenthAt(dspTime)) * music.Pitch;

        AudioSource AddVoice()
        {
            var voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            return voice;
        }

        static void Play(AudioSource voice, AudioClip clip, float pitch = 1f)
        {
            voice.clip = clip;
            voice.pitch = pitch;
            voice.Play();
        }

        static void PlayAt(double dspTime, AudioSource voice, AudioClip clip, float pitch)
        {
            voice.clip = clip;
            voice.pitch = pitch;
            voice.PlayScheduled(dspTime);
        }

        static float Vary(float range) => Random.Range(1f - range, 1f + range);
    }
}
