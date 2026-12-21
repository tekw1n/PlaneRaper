using UnityEngine;
using UnityEngine.Pool;

namespace PlaneRaper
{
    // Spawns enemies from the top edge. Placeholder timing until WavePatternSO formations replace it.
    public class WaveDirector : MonoBehaviour
    {
        const float OffscreenMargin = 1.5f; // world units outside the screen where enemies spawn and despawn

        [SerializeField] EnemyController enemyPrefab;
        [SerializeField] EnemyDataSO[] enemies;
        [SerializeField, Min(0.1f)] float spawnIntervalSeconds = 1.2f;
        [SerializeField, Min(0f)] float edgePadding = 0.5f;

        ObjectPool<EnemyController> pool;
        Camera cam;
        float nextSpawnTime;

        void Awake()
        {
            cam = Camera.main;
            pool = new ObjectPool<EnemyController>(
                () => Instantiate(enemyPrefab),
                enemy => enemy.gameObject.SetActive(true),
                enemy => enemy.gameObject.SetActive(false),
                enemy => Destroy(enemy.gameObject),
                defaultCapacity: 16, maxSize: 64);
        }

        void Update()
        {
            if (Time.time < nextSpawnTime) return;

            nextSpawnTime = Time.time + spawnIntervalSeconds;
            Spawn(enemies[Random.Range(0, enemies.Length)]);
        }

        void Spawn(EnemyDataSO data)
        {
            Vector2 center = cam.transform.position;
            float margin = edgePadding + (data.movement == EnemyDataSO.MovementType.Sine ? data.sineAmplitude : 0f);
            float halfRange = Mathf.Max(0f, cam.orthographicSize * cam.aspect - margin);

            var position = new Vector2(center.x + Random.Range(-halfRange, halfRange), center.y + cam.orthographicSize + OffscreenMargin);
            float minY = center.y - cam.orthographicSize - OffscreenMargin;
            pool.Get().Init(data, position, minY, pool.Release);
        }
    }
}
