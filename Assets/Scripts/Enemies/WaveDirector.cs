using UnityEngine;
using UnityEngine.Pool;

namespace PlaneRaper
{
    // Plays wave patterns from the top edge. Pattern choice, pacing and speed come from DifficultyDirector.
    public class WaveDirector : MonoBehaviour
    {
        const float OffscreenMargin = 1.5f; // world units outside the screen where enemies spawn and despawn

        [SerializeField] GameBalanceSO balance;
        [SerializeField] EnemyController enemyPrefab;
        [SerializeField] Explosion explosionPrefab;
        [SerializeField] WavePatternSO[] patterns;
        [SerializeField, Min(0f)] float edgePadding = 0.5f;

        ObjectPool<EnemyController> pool;
        ObjectPool<Explosion> explosions;
        Camera cam;
        DifficultyDirector difficulty;
        float runSeconds; // own clock: Time.time does not reset when the scene reloads for a new run
        float gapLeft;
        WavePatternSO wave;
        float waveSeconds;
        int nextEntry;

        void Awake()
        {
            cam = Camera.main;
            difficulty = new DifficultyDirector(balance);
            pool = new ObjectPool<EnemyController>(
                CreateEnemy,
                enemy => enemy.gameObject.SetActive(true),
                enemy => enemy.gameObject.SetActive(false),
                enemy => Destroy(enemy.gameObject),
                defaultCapacity: 16, maxSize: 64);
            explosions = new ObjectPool<Explosion>(
                () => Instantiate(explosionPrefab),
                explosion => explosion.gameObject.SetActive(true),
                explosion => explosion.gameObject.SetActive(false),
                explosion => Destroy(explosion.gameObject),
                defaultCapacity: 16, maxSize: 64);
        }

        EnemyController CreateEnemy()
        {
            var enemy = Instantiate(enemyPrefab);
            enemy.Killed += OnEnemyKilled; // once per pooled instance
            return enemy;
        }

        void OnEnemyKilled(EnemyController enemy) => explosions.Get().Play(enemy.transform.position, explosions.Release);

        void Update()
        {
            runSeconds += Time.deltaTime;
            gapLeft -= Time.deltaTime;
            if (gapLeft > 0f) return;

            if (wave == null)
            {
                wave = difficulty.NextPattern(patterns, runSeconds, Random.value);
                waveSeconds = 0f;
                nextEntry = 0;
            }
            if (wave == null || (nextEntry == 0 && !HasRoomFor(wave))) return;

            while (nextEntry < wave.entries.Length && wave.entries[nextEntry].delay <= waveSeconds) Spawn(wave.entries[nextEntry++]);
            waveSeconds += Time.deltaTime;

            if (nextEntry < wave.entries.Length) return;
            wave = null;
            gapLeft = difficulty.WaveGap(runSeconds);
        }

        // A wave waits for room as a whole, so a formation is never cut in half. An empty screen always has room.
        bool HasRoomFor(WavePatternSO pattern) =>
            pool.CountActive == 0 || pool.CountActive + pattern.entries.Length <= balance.maxAliveEnemies;

        void Spawn(WavePatternSO.Entry entry)
        {
            var data = entry.enemy;
            Vector2 center = cam.transform.position;
            float margin = edgePadding + (data.movement == EnemyDataSO.MovementType.Sine ? data.sineAmplitude : 0f);
            float halfRange = Mathf.Max(0f, cam.orthographicSize * cam.aspect - margin);

            var position = new Vector2(center.x + entry.x * halfRange, center.y + cam.orthographicSize + OffscreenMargin);
            float minY = center.y - cam.orthographicSize - OffscreenMargin;
            pool.Get().Init(data, position, minY, difficulty.SpeedMultiplier(runSeconds), pool.Release);
        }
    }
}
