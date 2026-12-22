using System;
using UnityEngine;

[RequireComponent(typeof(HealthManager))]
[RequireComponent(typeof(PlayerCombat))]
[RequireComponent(typeof(SpriteManager))]
[RequireComponent(typeof(StatsManager))]
public class PlayerConfig : MonoBehaviour
{
    public GameObject gameOver;
    private Vector3 startPos = new Vector3(0, 0, 0);
    private SpriteManager sprite;
    private HealthManager health;
    private PlayerCombat combat;
    private StatsManager stats;

    public Vector3 StartPos()
    {
        return startPos;
    }
    public SpriteManager Sprite()
    {
        return sprite;
    }
    public HealthManager Health()
    {
        return health;
    }
    public StatsManager Stats()
    {
        return stats;
    }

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

        // Set atk, def, health (cast to int to truncate decimals)
        stats.SetStat(PlayerStat.Def, (int)health.defense);
        stats.SetStat(PlayerStat.Atk, (int)combat.atkDamage);
        stats.SetStat(PlayerStat.Health, (int)health.currentHealth);
    }

    public void Die()
    {
        if (IsDead()) return;
        
        // Set health to 0
        health.Kill();
        sprite.Die();
        // Only play death anim once
        sprite.FreezeOnceFor(SpriteState.Die);

        // Show game over screen
        gameOver.SetActive(true);
    }

    public bool IsDead()
    {
        return sprite.Is(SpriteState.Die);
    }
}
