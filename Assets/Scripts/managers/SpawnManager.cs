using UnityEngine;

public class SpawnManager : MonoBehaviour
{

    [Header("Ayarlar")]
    [SerializeField] private GameObject[] enemyPrefab; // hangi dusmanin spawn edilecegi
    [SerializeField] private float spawnRate = 2f; // dusman spawn araligi

    private float nextSpawnTime = 0f; // sonraki spawn zamani
    private float minX, maxX; // spawn edilecek x koordinatlari

    private void Start()
    {
        Camera mainCamera = Camera.main;
        Vector2 screenBounds = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, 0));

        maxX = screenBounds.x - 0.5f; // sag kenar
        minX = -screenBounds.x + 0.5f; // sol kenar
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnEnemy();

            float currentRate = spawnRate / GameManager.instance.gameSpeed;
            nextSpawnTime = Time.time + currentRate;

        }
    }

    void SpawnEnemy()
    {

        float randomX = Random.Range(minX, maxX);
        Vector2 spawnPosition = new Vector2(randomX, 6f); // dusmanin spawn pozisyonu
        
        int randomIndex = Random.Range(0, enemyPrefab.Length); // rastgele dusman sec

        Instantiate(enemyPrefab[randomIndex], spawnPosition, Quaternion.identity); // dusmani spawn et

    }

}
