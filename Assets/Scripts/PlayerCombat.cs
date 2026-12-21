using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SpriteManager))]
[RequireComponent(typeof(StatsManager))]
[RequireComponent(typeof(AudioSource))]
public class PlayerCombat : MonoBehaviour
{
    public AudioClip atkSfx;
    private SpriteManager sprite;
    private StatsManager stats;
    public float atkDamage = 10f;
    public float atkDist = 0.5f;
    private int killCount = 0;
    private AudioSource audio;

    void Awake()
    {
        audio = GetComponent<AudioSource>();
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
                enemyHp.Damage(atkDamage);
            }

            // Add to killcount if died
            if (enemyHp.IsDead()) killCount++;
        }

        stats.SetStat(PlayerStat.Kills, killCount);
    }
}
