using UnityEngine;

public class PowerUp : MonoBehaviour
{

    public PowerUpType powerUpType;
    [SerializeField] private float speed = 3f;

    void update()
    {

        transform.Translate(Vector2.down * speed * Time.deltaTime); // asagi dogru suzulsun

        if(transform.position.y < -10f)
        {
            Destroy(gameObject);
        }

    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.ActivatePowerUp(powerUpType);
            }

            Destroy(gameObject);
        }

    }

}
