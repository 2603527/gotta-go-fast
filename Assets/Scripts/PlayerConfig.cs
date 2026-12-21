using UnityEngine;

[RequireComponent(typeof(HealthManager))]
[RequireComponent(typeof(PlayerCombat))]
[RequireComponent(typeof(SpriteManager))]
public class PlayerConfig : MonoBehaviour
{
    public Vector3 startPos = new Vector3(0, 0, 0);
    public SpriteManager sprite;
    public HealthManager health;
    public PlayerCombat combat;
    private bool isDead = false;
    
    void Start()
    {
        sprite = GetComponent<SpriteManager>();
        health = GetComponent<HealthManager>();
        combat = GetComponent<PlayerCombat>();
        transform.position = startPos + new Vector3(0, 2, 0);
    }

    void Update()
    {
        if (health.IsDead()) Die();
    }

    public void Die()
    {
        if (IsDead()) return;

        isDead = true;
        sprite.Die();
        // Only play death anim once
        sprite.FreezeOnceFor(SpriteState.Die);
    }

    public bool IsDead()
    {
        return isDead;
    }
}
