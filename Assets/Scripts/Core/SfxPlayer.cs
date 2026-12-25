using UnityEngine;

namespace PlaneRaper
{
    // GDD 8.2: sound effects of a run. Loudness is baked into the clips by Tools/generate_sfx.py.
    // Every kind of sound has its own sources, because changing a source's pitch bends whatever it still plays.
    public class SfxPlayer : MonoBehaviour
    {
        const int KillsPerSemitone = 3;
        const int MaxSemitones = 7; // a fifth, reached at combo x21; higher gets shrill
        const float ShotPitchRange = 0.03f; // keeps the constant fire from sounding like a machine
        const float GameOverDelay = 0.3f; // real time; the last hit rings out first

        [SerializeField] PlayerWeapon weapon;
        [SerializeField] HealthController player;
        [SerializeField] WaveDirector waves;
        [SerializeField] ComboManager combo;
        [SerializeField] FeverController fever;
        [SerializeField] TimeController time;
        [SerializeField] AudioLowPassFilter muffle; // on the AudioListener
        [SerializeField] AudioClip shot;
        [SerializeField] AudioClip feverShot;
        [SerializeField] AudioClip[] explosions;
        [SerializeField] AudioClip shockwave;
        [SerializeField] AudioClip hurt;
        [SerializeField] AudioClip nearMiss;
        [SerializeField] AudioClip feverStart;
        [SerializeField] AudioClip slowMoIn;
        [SerializeField] AudioClip slowMoOut;
        [SerializeField] AudioClip gameOver;

        AudioSource shotVoice, hurtVoice, nearMissVoice, jingleVoice, slowMoVoice;
        AudioSource[] killVoices, blastVoices;
        int nextKillVoice, nextBlastVoice;
        int heardNearMisses;
        bool killed, blasted;
        bool wasFever, wasSlowMo;

        void Awake()
        {
            shotVoice = AddVoice();
            hurtVoice = AddVoice();
            nearMissVoice = AddVoice();
            jingleVoice = AddVoice();
            slowMoVoice = AddVoice();
            slowMoVoice.bypassListenerEffects = true; // the entry sound itself stays clear
            killVoices = new[] { AddVoice(), AddVoice(), AddVoice(), AddVoice() };
            blastVoices = new[] { AddVoice(), AddVoice() };
        }

        void OnEnable()
        {
            weapon.Fired += OnFired;
            waves.EnemyKilled += OnEnemyKilled;
            player.Damaged += OnDamaged;
            player.Died += OnDied;
        }

        void OnDisable()
        {
            weapon.Fired -= OnFired;
            waves.EnemyKilled -= OnEnemyKilled;
            player.Damaged -= OnDamaged;
            player.Died -= OnDied;
        }

        /// <summary>Each step of the combo lifts the explosions by a semitone, up to a cap (GDD 3.3).</summary>
        public static float PitchFor(int combo) => Mathf.Pow(2f, Mathf.Min(combo / KillsPerSemitone, MaxSemitones) / 12f);

        void OnFired() => Play(shotVoice, fever.IsActive ? feverShot : shot, Random.Range(1f - ShotPitchRange, 1f + ShotPitchRange));

        // Played in LateUpdate: the combo is up to date by then, and several kills in one frame make one sound.
        void OnEnemyKilled(EnemyController enemy)
        {
            if (enemy.Data.blastDamage > 0) blasted = true;
            else killed = true;
        }

        void OnDamaged() => Play(hurtVoice, hurt);

        void OnDied()
        {
            wasSlowMo = false; // death ends slow-motion without its exit sound
            jingleVoice.clip = gameOver;
            jingleVoice.PlayDelayed(GameOverDelay);
        }

        void LateUpdate()
        {
            if (killed) Play(killVoices[nextKillVoice++ % killVoices.Length], explosions[Random.Range(0, explosions.Length)], PitchFor(combo.Run.Combo));
            if (blasted) Play(blastVoices[nextBlastVoice++ % blastVoices.Length], shockwave);
            killed = blasted = false;

            if (combo.Run.NearMisses != heardNearMisses) Play(nearMissVoice, nearMiss);
            heardNearMisses = combo.Run.NearMisses;

            if (fever.IsActive && !wasFever) Play(jingleVoice, feverStart);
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
    }
}
