using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteManager))]
[RequireComponent(typeof(HealthManager))]
[RequireComponent(typeof(StatsManager))]
[RequireComponent(typeof(AudioSource))]
public class PlayerCombat : MonoBehaviour
{
    // Percentage chance of boosting a random stat when killing enemy
    public float boostStatChance = 50f;
    // Range of values to boost stats by
    public float[] healthBoost = { 5, 9 };
    public float[] defBoost = { 2, 4 };
    public float[] atkBoost = { 1, 3 };
    public AudioClip atkSfx;
    private PlayerConfig player;
    private SpriteManager sprite;
    private StatsManager stats;
    private HealthManager health;
    public float atkDamage = 10f;
    public float atkDist = 0.5f;
    private int killCount = 0;
    private AudioSource audio;
    private Coroutine statCoroutine;

    void Awake()
    {
        audio = GetComponent<AudioSource>();
        sprite = GetComponent<SpriteManager>();
        stats = GetComponent<StatsManager>();
        health = GetComponent<HealthManager>();
        player = GetComponent<PlayerConfig>();
    }

    void Update()
    {
        if (player.IsDead()) return;

        bool attacking = Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.leftButton.isPressed;

        // Attack if mouse pressed & animation finished
        if (attacking && !sprite.Is(SpriteState.Attack))
        {
            sprite.Attacking();
            sprite.RelinquishOnce(SpriteState.Attack);
            sprite.NextSet();

            if (atkSfx) audio.PlayOneShot(atkSfx);
        }

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            HealthManager enemyHp = enemy.GetComponent<HealthManager>();

            // Damage any nearby enemies during attack animation midpooint
            float dist = Vector3.Distance(sprite.transform.position, enemy.transform.position);
            if (sprite.Is(SpriteState.Attack) && sprite.SpriteProgression() >= 0.5 && dist <= atkDist)
            {
                // Add to killcount if died
                if (enemyHp.Damage(atkDamage))
                {
                    killCount++;

                    // Boost random stat & show stat alert
                    if (Random.Range(0, 100) <= boostStatChance)
                    {
                        BoostStat();
                    }
                }
            }
        }

        stats.SetStat(PlayerStat.Kills, killCount);
    }

    void BoostStat()
    {
        // Choose random stat to boost (health, def, atk)
        float rand = Random.Range(0, 4);
        if (rand <= 1)
        {
            float healValue = (int)Random.Range(healthBoost[0], healthBoost[1]);

            // Increase max health
            health.BoostHealth(healValue);
            // Also heal the player based on the value
            health.Heal(healValue);

            stats.StatIncreaseAlert(PlayerStat.Health, healValue);
        }
        else if (rand <= 2)
        {
            float defValue = (int)Random.Range(defBoost[0], defBoost[1]);

            // Increase defense
            health.BoostDef(defValue);
            stats.StatIncreaseAlert(PlayerStat.Def, defValue);
        }
        else if (rand <= 3)
        {
            float atkValue = (int)Random.Range(atkBoost[0], atkBoost[1]);

            // Increase attack
            atkDamage += atkValue;
            stats.StatIncreaseAlert(PlayerStat.Atk, atkValue);
        }
    }
}
