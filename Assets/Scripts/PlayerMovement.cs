using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private float jumpHeight = 5f;
    private float moveSpeed = 5f;
    public PlayerConfig player;
    public PlayerSprite sprite;
    private Rigidbody2D rb;
    private Collider2D playerCollider;
    void Start()
    {
        // Declare player component vars
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
    }

    private Rigidbody2D[] surfaces()
    {
        return FindObjectsByType<Rigidbody2D>();
    }

    // Check if the player is standing on a surface
    private bool grounded()
    {
        foreach (Rigidbody2D floor in surfaces())
        {
            Collider2D floorCollider = floor.GetComponent<Collider2D>();

            if (floorCollider != null &&
                playerCollider.IsTouching(floorCollider))
            {
                return true;
            }
        }

        return false;
    }


    void Update()
    {
        if (player.IsDead()) return;

        float moveDirection = 0f;

        // Check where player is moving
        bool movingLeft = Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed;
        bool movingRight = Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed;
        bool movingUp = Keyboard.current.spaceKey.isPressed || Keyboard.current.wKey.isPressed;
        bool movingX = movingLeft || movingRight;

        // Rotate player to face direction
        if (movingLeft) transform.localScale = new Vector3(-1, 1, 1);
        else if (movingRight) transform.localScale = new Vector3(1, 1, 1);

        if (movingLeft) moveDirection = -1f;
        if (movingRight) moveDirection = 1f;

        // Set linear velocity of rigidbody using move speed
        rb.linearVelocity = new Vector2(
            moveDirection * moveSpeed,
            rb.linearVelocity.y
        );

        // Move player up if jumping & grounded
        if (movingUp && grounded())
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpHeight
            );
        }

        if (grounded())
        {
            sprite.Relinquish(PlayerSpriteState.Jump);
            sprite.UnfreezeFor(PlayerSpriteState.Jump);
        }
        else
        {
            sprite.Jumping();

            // Only play animation once
            sprite.FreezeOnceFor(PlayerSpriteState.Jump);
        }

        if (!movingX) sprite.Relinquish(PlayerSpriteState.Run);
        else sprite.Running();

        if (grounded() && !movingX) sprite.Idle();
    }
}