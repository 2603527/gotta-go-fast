using UnityEngine;

public class BoulderMovement : MonoBehaviour
{
    public CameraConfig camera;
    public float moveSpeed = 3f;
    public float rotateSpeed = 360f;
    public float acceleration = 0.01f;
    private int frames = 0;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        frames++;

        // Speed up every 10 seconds
        if (frames % 600 == 0)
        {
            moveSpeed += acceleration;
        }

        // Tp to camera if left frame
        if (camera.LeftPos() > transform.position.x + (sprite.bounds.size.x / 2))
        {
            transform.position = new Vector3(camera.LeftPos() - sprite.bounds.size.x / 2, transform.position.y, transform.position.x);
        }

        rb.linearVelocity = new Vector2(
            1f * moveSpeed,
            rb.linearVelocity.y
        );
        rb.angularVelocity = -rotateSpeed;
    }
}
