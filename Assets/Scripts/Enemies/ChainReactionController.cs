using UnityEngine;
using UnityEngine.Pool;

namespace PlaneRaper
{
    // GDD 3.6: a killed Reactor sends out a shockwave. Enemies it kills arrive here too, so Reactors set each other off.
    // A chain always ends, because every enemy dies only once.
    public class ChainReactionController : MonoBehaviour
    {
        const float ShakePixels = 3f;

        [SerializeField] WaveDirector waves;
        [SerializeField] Shockwave shockwavePrefab;
        [SerializeField] CameraShake shake;

        ObjectPool<Shockwave> pool;
        Camera cam;

        void Awake()
        {
            cam = Camera.main;
            pool = new ObjectPool<Shockwave>(
                () => Instantiate(shockwavePrefab),
                wave => wave.gameObject.SetActive(true),
                wave => wave.gameObject.SetActive(false),
                wave => Destroy(wave.gameObject),
                defaultCapacity: 4, maxSize: 16);
        }

        void OnEnable() => waves.EnemyKilled += OnEnemyKilled;
        void OnDisable() => waves.EnemyKilled -= OnEnemyKilled;

        void OnEnemyKilled(EnemyController enemy)
        {
            if (enemy.Data.blastDamage <= 0) return;

            float maxY = cam.transform.position.y + cam.orthographicSize;
            pool.Get().Launch(enemy.transform.position, enemy.Data.blastDamage, maxY, pool.Release);
            shake.Play(ShakePixels);
        }
    }
}
