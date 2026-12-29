using UnityEngine;
using UnityEngine.Pool;

namespace PlaneRaper
{
    // Plays wave patterns from the top edge. Pattern choice, pacing and speed come from DifficultyDirector.
    public class WaveDirector : MonoBehaviour
    {
        const float OffscreenMargin = 1.5f; // world units outside the screen where enemies spawn and despawn
        const float MuzzleOffset = 0.7f; // world units from an enemy's centre down to its nose
        const float BulletMargin = 0.3f; // world units outside the screen, so enemy bullets do not vanish while still visible

        [SerializeField] GameBalanceSO balance;
        [SerializeField] EnemyController enemyPrefab;
        [SerializeField] Explosion explosionPrefab;
        [SerializeField] EnemyBullet enemyBulletPrefab;
        [SerializeField] HealthController player;
        [SerializeField] WavePatternSO[] patterns;
        [SerializeField, Min(0f)] float edgePadding = 0.5f;

        ObjectPool<EnemyController> pool;
        ObjectPool<Explosion> explosions;
        ObjectPool<EnemyBullet> enemyBullets;
        Camera cam;
        DifficultyDirector difficulty;
        float runSeconds; // own clock: Time.time does not reset when the scene reloads for a new run
        float gapLeft;
        WavePatternSO wave;
        float waveSeconds;
        int nextEntry;

        public event System.Action<EnemyController> EnemyKilled; // raised before the enemy returns to the pool
        public event System.Action NearMissed;

        /// <summary>Speed level that is due by run time. WorldSpeed enters it on the next bar of the music.</summary>
        public int SpeedLevel => difficulty.SpeedLevel(runSeconds);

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
            enemyBullets = new ObjectPool<EnemyBullet>(
                CreateEnemyBullet,
                bullet => bullet.gameObject.SetActive(true),
                bullet => bullet.gameObject.SetActive(false),
                bullet => Destroy(bullet.gameObject),
                defaultCapacity: 16, maxSize: 64);
        }

        EnemyController CreateEnemy()
        {
            var enemy = Instantiate(enemyPrefab);
            enemy.Killed += OnEnemyKilled; // once per pooled instance
            enemy.Fired += OnEnemyFired;
            return enemy;
        }

        EnemyBullet CreateEnemyBullet()
        {
            var bullet = Instantiate(enemyBulletPrefab);
            bullet.NearMissed += () => NearMissed?.Invoke(); // once per pooled instance
            return bullet;
        }

        void OnEnemyKilled(EnemyController enemy)
        {
            explosions.Get().Play(enemy.transform.position, explosions.Release);
            EnemyKilled?.Invoke(enemy);
        }

        void OnEnemyFired(EnemyController enemy)
        {
            if (enemyBullets.CountActive >= balance.maxEnemyBullets) return;

            Vector2 muzzle = enemy.transform.position + Vector3.down * MuzzleOffset;
            var halfSize = new Vector2(cam.orthographicSize * cam.aspect + BulletMargin, cam.orthographicSize + BulletMargin);
            var area = new Rect((Vector2)cam.transform.position - halfSize, 2f * halfSize);
            enemyBullets.Get().Launch(muzzle, player, balance.enemyBulletSpeed, balance.nearMissRadius, area, enemyBullets.Release);
        }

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
            float holdY = center.y + cam.orthographicSize * 2f / 3f; // middle of the upper third
            pool.Get().Init(data, position, minY, holdY, difficulty.SpeedMultiplier(runSeconds), pool.Release);
        }
    }
}
