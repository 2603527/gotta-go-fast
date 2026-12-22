using System;
using UnityEngine;

public class BoulderMovement : MonoBehaviour
{
    public PlayerConfig player;
    public CameraConfig camera;
    public float moveSpeed = 3f;
    public float rotateSpeed = 360f;
    public float acceleration = 0.01f;
    public float maxDistFromPlayer = 100f;
    private int frames = 0;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();

        // Teleport to camera edge
        rb.position = player.StartPos() + new Vector3(camera.LeftPos(), sprite.bounds.size.y / 2, 0);
    }

    void FixedUpdate()
    {
        frames++;

        // Speed up every 10 seconds
        if (frames % 600 == 0)
        {
            moveSpeed += acceleration;
        }

        // Ensure boulder never moves too far from player
        if (Vector3.Distance(player.transform.position, transform.position) > maxDistFromPlayer)
        {
            transform.position = new Vector3(camera.LeftPos() - sprite.bounds.size.x / 2, transform.position.y, transform.position.x);
        }

        /* Tp to camera if leaves frame 
        if (camera.LeftPos() > transform.position.x + (sprite.bounds.size.x / 2) || camera.RightPos() < transform.position.x - (sprite.bounds.size.x / 2))
        {
            transform.position = new Vector3(camera.LeftPos() - sprite.bounds.size.x / 2, transform.position.y, transform.position.x);
        } */

        // Move continuously along x axis
        rb.linearVelocity = new Vector2(
            1f * moveSpeed,
            0
        );
        rb.angularVelocity = -rotateSpeed;
    }
}
