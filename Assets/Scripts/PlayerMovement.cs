using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private float jumpHeight = 9f;
    private float moveSpeed = 5f;

    public Sprite idleSprite;
    public Sprite runSprite1;
    public Sprite runSprite2;
    public Sprite runSprite3;
    public Sprite jumpSprite;
    public int changeSpriteInterval = 20;
    private SpriteRenderer sprite;
    private Rigidbody2D rb;
    private Collider2D playerCollider;

    private int lastChangedSprite = -1;
    private int runSpriteIndex;

    private int frames = 0;

    void Start()
    {
        // Declare player component vars
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        sprite = GetComponent<SpriteRenderer>();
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
        frames++;

        float moveDirection = 0f;
        // Check where player is moving
        bool movingLeft = Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed; //Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A);
        bool movingRight = Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed; // Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D);
        bool movingUp = Keyboard.current.spaceKey.isPressed || Keyboard.current.wKey.isPressed; // (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space));

        // Update sprite based on movement
        if (!grounded() && jumpSprite) {
            sprite.sprite = jumpSprite;
        } else if ((movingLeft || movingRight) && (runSprite1 || runSprite2 || runSprite3) && (frames - lastChangedSprite > changeSpriteInterval || lastChangedSprite == -1))
        {
            if (runSpriteIndex == 0 && runSprite1) sprite.sprite = runSprite1;
            if (runSpriteIndex == 1 && runSprite2) sprite.sprite = runSprite2;
            if (runSpriteIndex == 2 && runSprite3) sprite.sprite = runSprite3;

            if (runSpriteIndex == 2) runSpriteIndex = 0;
            else runSpriteIndex++;

            lastChangedSprite = frames;
        } else if (!movingLeft && !movingRight) {
            sprite.sprite = idleSprite;
        }

        // Rotate sprite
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

    }
}