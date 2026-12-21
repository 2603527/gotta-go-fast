using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteManager))]
[RequireComponent(typeof(StatsManager))]
public class PlayerCombat : MonoBehaviour
{
    private SpriteManager sprite;
    private StatsManager stats;
    public float atkDamage = 10f;
    public float atkDist = 0.5f;

    void Awake()
    {
        sprite = GetComponent<SpriteManager>();
        stats = GetComponent<StatsManager>();
    }

    void Update()
    {
        bool attacking = Mouse.current.leftButton.wasPressedThisFrame;

        // Attack if mouse pressed & animation finished
        if (attacking && !sprite.Is(SpriteState.Attack))
        {
            sprite.Attacking();
            sprite.RelinquishOnce(SpriteState.Attack);
            sprite.NextSet();
        }

        int kills = 0;
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            // Set killcount
            if (enemy.GetComponent<EnemyLogic>().IsDead())
            {
                kills++;
                continue;
            }
            ;

            // Damage any nearby enemies during attack animation midpooint
            float dist = Vector3.Distance(sprite.transform.position, enemy.transform.position);
            if (sprite.Is(SpriteState.Attack) && sprite.SpriteProgression() >= 0.5 && dist <= atkDist)
            {
                enemy.GetComponent<HealthManager>().Damage(atkDamage);
            }
        }

        stats.SetStat(PlayerStat.Kills, kills.ToString());
    }
}
