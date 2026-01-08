using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float paddingX = 0.5f;  // kenar bosluklari
    [SerializeField] private float paddingY = 0.5f;


    private Rigidbody2D rb;
    private Vector2 movement;
    private Vector2 minBounds;
    private Vector2 maxBounds;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        InitBounds();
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
    }

    private void FixedUpdate()
    {
        Vector2 newPos = rb.position + movement * moveSpeed * Time.fixedDeltaTime;

        newPos.x = Mathf.Clamp(newPos.x, minBounds.x + paddingX, maxBounds.x - paddingX);
        newPos.y = Mathf.Clamp(newPos.y, minBounds.y + paddingY, maxBounds.y - paddingY);

        rb.MovePosition(newPos);
    }

}
