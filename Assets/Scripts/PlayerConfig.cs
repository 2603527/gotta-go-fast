using UnityEngine;

[RequireComponent(typeof(HealthManager))]
[RequireComponent(typeof(PlayerCombat))]
[RequireComponent(typeof(SpriteManager))]
[RequireComponent(typeof(StatsManager))]
public class PlayerConfig : MonoBehaviour
{
    public Vector3 startPos = new Vector3(0, 0, 0);
    public SpriteManager sprite;
    public HealthManager health;
    public PlayerCombat combat;
    private StatsManager stats;
    private bool isDead = false;

    void Start()
    {
        sprite = GetComponent<SpriteManager>();
        health = GetComponent<HealthManager>();
        combat = GetComponent<PlayerCombat>();
        stats = GetComponent<StatsManager>();
        transform.position = startPos + new Vector3(0, 2, 0);
    }

    void Update()
    {
        // Kill if health goes to 0
        if (health.IsDead()) Die();

        // Set atk, def, health
        stats.SetStat(PlayerStat.Def, health.defense);
        stats.SetStat(PlayerStat.Atk, combat.atkDamage);
        stats.SetStat(PlayerStat.Health, health.currentHealth);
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
