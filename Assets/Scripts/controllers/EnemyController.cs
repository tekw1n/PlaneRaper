using UnityEngine;

public class EnemyController : MonoBehaviour
{

    [SerializeField] private float speed = 5f; // dusmanin hareket hizi
    [SerializeField] private int health = 1; // dusmanin cani
    [SerializeField] private int scoreValue = 10; // skor

    [Header("Eþya Düþürme (Loot)")]
    [SerializeField] private GameObject[] powerUpPrefabs; // dusebilecek esyalarýn listesi
    [SerializeField] private float dropChance = 20f;      // %20 ihtimal

    void Update()
    {
        
        transform.Translate(Vector2.down * speed * GameManager.instance.gameSpeed * Time.deltaTime, Space.World); // dusman asagi dogru hareket eder   

        
        if ( transform.position.y < -10f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if (transform.position.y > 5.5f) // eger dusman ekrana girmediyse yok olmasin
        {
            return;
        }

        if (other.CompareTag("Bullet")) // eger mermi ile carpistiysa
        {
            health--; // cani azalir
            Destroy(other.gameObject); // mermiyi yok et
            if (health <= 0)
            {
                Die(); // eger cani bitti ise dusmani yok et
            }
        }
        else if(other.CompareTag("Player")) // eger oyuncu ile carpistiysa
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if ( player != null)
            {
                player.TakeDamage(1); // 1 can azalsin
            }
            Die(); // dusmani yok et
        }

        void Die()
        {

            if(GameManager.instance != null)
            {
                GameManager.instance.AddScore(scoreValue);
            }

            DropPowerUp();

            // ileride buraya patlama efekti ve ses eklencek
            Destroy(gameObject);
        }

        void DropPowerUp()
        {
            float randomValue = Random.Range(0f, 100f);

            if (randomValue <= dropChance)
            {
                int randomIndex = Random.Range(0, powerUpPrefabs.Length);
                Instantiate(powerUpPrefabs[randomIndex], transform.position, Quaternion.identity);
            }
        }

    }

}
