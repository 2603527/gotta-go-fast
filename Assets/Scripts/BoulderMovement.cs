using UnityEngine;

public class BoulderMovement : MonoBehaviour
{
    public float speed = 5f;
    public float acceleration = 0.01f;
    private int frames = 0;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
     
    void Update()
    {
        frames++;

        // Speed up every 10 seconds
        if (frames % 600 == 0)
        {
            speed += acceleration;
        }

        rb.linearVelocity = transform.right * speed;
    }
}
