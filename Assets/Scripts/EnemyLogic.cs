using UnityEngine;

[RequireComponent(typeof(HealthManager))]
[RequireComponent(typeof(SpriteManager))]
public class EnemyLogic : MonoBehaviour
{
    public CameraConfig camera;
    public PlayerConfig player;
    public Collider2D boulder;
    // Max dist from player before moving towards 
    public float moveDist = 10f;
    public float damage = 5f;
    // Max dist from player before attacking
    public float attackDist = 0.75f;
    public float moveSpeed = 5f;
    public bool canFly = false;
    private SpriteManager sprite;
    private HealthManager health;
    private SpriteState state = SpriteState.Idle;
    private Rigidbody2D rb;
    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<HealthManager>();
        sprite = GetComponent<SpriteManager>();

        // Ignore collisison with boulder & player
        Physics2D.IgnoreCollision(
            GetComponent<Collider2D>(),
            boulder
        );
        Physics2D.IgnoreCollision(
            GetComponent<Collider2D>(),
            player.GetComponent<Collider2D>()
        );
    }

    void FixedUpdate()
    {
        if (state == SpriteState.Die) return;

        float playerDist = Vector3.Distance(player.transform.position, transform.position);

        bool shouldAttack = playerDist <= attackDist;
        bool shouldRun = playerDist <= moveDist;
        bool shouldIdle = !shouldAttack && !shouldRun;

        // If close enough to player, play attack animation
        if (shouldAttack) sprite.Attacking();
        // Stop attacking once animation is over
        else sprite.RelinquishOnce(SpriteState.Attack);

        // If player is close, move to player 
        if (shouldRun)
        {
            sprite.Running();

            // Wait til done attacking
            if (sprite.Is(SpriteState.Run))
            {
                rb.MovePosition(
                    Vector2.MoveTowards(
                        rb.position,
                        canFly ? player.GetComponent<Rigidbody2D>().position : new Vector2(player.GetComponent<Rigidbody2D>().position.x, 0),
                        moveSpeed * Time.fixedDeltaTime
                    )
                );
            }
        }
        else sprite.Relinquish(SpriteState.Run);

        if (shouldIdle) sprite.Idle();
        // Face player if in sights
        else
        {
            Vector3 scale = transform.localScale;
            scale.x = player.transform.position.x < transform.position.x
                ? -Mathf.Abs(scale.x)
                : Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
    }

    void Update()
    {
        if (health.IsDead())
        {
            Die();
            return;
        }

        float playerDist = Vector3.Distance(player.transform.position, transform.position);

        // Damage player if close enough & attack animation halfway
        if (sprite.Is(SpriteState.Attack) && sprite.SpriteProgression() >= 0.5 && playerDist <= attackDist)
        {
            player.health.Damage(damage);
        }

        // Check if enemy took damage from player
        if (player.sprite.Is(SpriteState.Attack) && player.sprite.SpriteProgression() >= 0.5 && playerDist <= attackDist)
        {
            health.Damage(player.combat.atkDamage);
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        sprite.Die();
        // Only play death anim once
        sprite.FreezeOnceFor(SpriteState.Die);
    }
}
