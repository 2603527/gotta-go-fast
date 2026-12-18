using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPhysics : MonoBehaviour
{
    public Sprite attackSprite;
    public Sprite damageSprite;
    public Sprite idleSprite;

    private SpriteRenderer sprite;
    private Rigidbody2D rb;
    private Collider2D collider;
    public int attackCooldown = 5;

    private int frames = 0;
    private int lastAttack = -1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        collider = GetComponent<Collider2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        bool attacking = Mouse.current.leftButton.wasPressedThisFrame;

        if (attacking)
        {
            sprite.sprite = attackSprite;
        } else if (lastAttack != -1 && frames - lastAttack > attackCooldown)
        {
            sprite.sprite = idleSprite;
            lastAttack = -1;
        }
    }
}
