using UnityEngine;

public class BulletController : MonoBehaviour
{

    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifeTime = 2f;  // 2 saniye sonra yok olmasi

    void Start()
    {
        Destroy(gameObject, lifeTime);  // belirli bir sure sonra yok et
    }

    void Update()
    {
        transform.Translate(Vector2.up * speed * GameManager.instance.gameSpeed * Time.deltaTime);  // yukari dogru hareket et
    
        if (transform.position.y > 6f)
        {
            Destroy(gameObject);  // ekranin ustunden cikarsa yok et
        }

    }

}
