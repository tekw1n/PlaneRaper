using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{


    [Header("Ayarlar")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float paddingX = 0.5f;  // kenar bosluklari
    [SerializeField] private float paddingY = 0.5f;


    private Rigidbody2D rb;
    private Vector2 movement;
    private Vector2 minBounds;
    private Vector2 maxBounds;
    [Header("Güçlendirme Durumlarý")]
    private bool isRapidFire = false;
    private bool isSpreadShot = false;


    [Header("Silah Ayarlari")]
    [SerializeField] private GameObject bulletPrefab; 
    [SerializeField] private Transform firePoint;

    private float nextFireTime = 0f;

    [Header("Can Ayarlarý")]
    [SerializeField] private int maxHealth = 3; // Maksimum can
    private int currentHealth;  



    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        InitBounds();

        currentHealth = maxHealth;
    }

    void InitBounds()  // kameranin gorunur alanini belirler
    {

        Camera mainCamera = Camera.main;
        minBounds = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, 0));
        maxBounds = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, 0));

    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)  // bosluk tusuna basildiysa ve atis zamani geldiyse
        {
            Shoot();
        }

    }

    void Shoot()
    {
        float currentFireRate = isRapidFire ? 0.1f : 0.2f;
        nextFireTime = Time.time + currentFireRate;

        if ( isSpreadShot)
        {
            Debug.Log("3'lü Ateþ Modu Aktif!");
            Instantiate(bulletPrefab, transform.position, Quaternion.Euler(0, 0, 15)); // sola dogru atis
            Instantiate(bulletPrefab, transform.position, Quaternion.identity); // duz atis
            Instantiate(bulletPrefab, transform.position, Quaternion.Euler(0, 0, -15)); // saga dogru atis
        }
        else
        {
            Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        }
    }

    private void FixedUpdate()
    {

        float extraSpeed = GameManager.instance.gameSpeed - 1f; // oyunun hizi 1den ne kadar uzaklasti
        float dampenedSpeed = 1f + (extraSpeed * 0.33f);
        

        Vector2 newPos = rb.position + movement * moveSpeed * dampenedSpeed * Time.fixedDeltaTime;

        newPos.x = Mathf.Clamp(newPos.x, minBounds.x + paddingX, maxBounds.x - paddingX);
        newPos.y = Mathf.Clamp(newPos.y, minBounds.y + paddingY, maxBounds.y - paddingY);

        rb.MovePosition(newPos);
    }

    public void ActivatePowerUp(PowerUpType type)
    {
        Debug.Log("Güçlendirme Alýndý: " + type.ToString());
        if (type == PowerUpType.RapidFire)
        {
            StartCoroutine(RapidFireRoutine());
        }
        else if (type == PowerUpType.SpreadShot)
        {
            StartCoroutine(SpreadShotRoutine());
        }
        else if (type == PowerUpType.Health)
        {
            if(currentHealth < maxHealth)
            {
                currentHealth++;
                Debug.Log("guncel can:" + currentHealth);
            }
        }
    }

    IEnumerator RapidFireRoutine()
    {
        isRapidFire = true;
        yield return new WaitForSeconds(5f);
        isRapidFire = false;
    }

    IEnumerator SpreadShotRoutine()
    {
        isSpreadShot = true;
        yield return new WaitForSeconds(5f);
        isSpreadShot = false;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("kalan can:"+ currentHealth);

        if(currentHealth <= 0)
        {
            Die();
        }
    }
    void Die()
    {
        Destroy(gameObject);
    }

}
