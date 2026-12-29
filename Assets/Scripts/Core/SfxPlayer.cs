using UnityEngine;

namespace PlaneRaper
{
    // GDD 8.2: sound effects of a run. Loudness is baked into the clips by Tools/generate_sfx.py.
    // Every kind of sound has its own sources, because changing a source's pitch bends whatever it still plays.
    public class SfxPlayer : MonoBehaviour
    {
        const int KillsPerNote = 3;
        static readonly int[] Scale = { 0, 2, 4, 7, 9, 12 }; // major pentatonic in the key of the music; higher than an octave gets shrill
        const float ShotPitchRange = 0.03f; // keeps the constant fire from sounding like a machine
        const float ExplosionPitchRange = 0.06f;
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

        /// <summary>The note over the explosions climbs the scale with the combo, up to a cap (GDD 3.3).</summary>
        public static float PitchFor(int combo) => Mathf.Pow(2f, Scale[Mathf.Min(combo / KillsPerNote, Scale.Length - 1)] / 12f);

        void OnFired()
        {
            shotTime = music.NextShotTime(shotTime, fever.IsActive ? FeverShotSixteenths : ShotSixteenths);
            PlayAt(shotTime, shotVoices[nextShotVoice++ % shotVoices.Length], fever.IsActive ? feverShot : shot, Vary(ShotPitchRange));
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

        void OnLeveledUp() => Play(speedUpVoice, speedUp, music.Tempo); // raised on the first beat of a bar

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
            if (killed) PlayAt(music.NextTime(1), noteVoices[nextNoteVoice++ % noteVoices.Length], killNote, PitchFor(combo.Run.Combo) * music.Tempo);
            if (blasted)
            {
                Play(blastVoices[nextBlastVoice++ % blastVoices.Length], shockwave);
                music.Duck();
            }
            killed = blasted = false;

            if (combo.Run.NearMisses != heardNearMisses) Play(nearMissVoice, nearMiss, music.Tempo);
            heardNearMisses = combo.Run.NearMisses;

            if (fever.IsActive && !wasFever)
            {
                PlayAt(music.NextTime(BeatGrid.SixteenthsPerBeat), jingleVoice, feverStart, music.Tempo); // together with the Fever layer
                music.Duck();
            }
            wasFever = fever.IsActive;

            if (time.IsSlowMoActive != wasSlowMo) Play(slowMoVoice, time.IsSlowMoActive ? slowMoIn : slowMoOut);
            wasSlowMo = time.IsSlowMoActive;
            muffle.enabled = wasSlowMo; // GDD 2.3
        }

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
