using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(SpriteManager))]
//[RequireComponent(typeof(AudioSource))]
public class HealthManager : MonoBehaviour
{
    public AudioClip hurtSfx;
    public AudioClip deathSfx;
    public float currentHealth = 100f;
    public float maxHealth = 100f;
    public float iframesDurationMs = 500;
    private bool isDead = false;
    public float defense = 10f;

    public GameObject healthBar;
    private Image background;
    private RectTransform fill;
    private float barWidth;
    private long lastHit = -1;
    private SpriteManager sprite;
    private AudioSource audio;

    void Awake()
    {
        sprite = GetComponent<SpriteManager>();
    }

    void Start()
    {
        audio = GetComponent<AudioSource>();
        background = healthBar.transform.Find("Background").GetComponent<Image>();
        fill = background.transform.Find("Fill").GetComponent<Image>().GetComponent<RectTransform>();
        currentHealth = maxHealth;

        barWidth = background.GetComponent<RectTransform>().rect.width;
    }

    void Update()
    {
        if (currentHealth <= 0 && !isDead)
        {
            isDead = true;
            if (deathSfx) audio.PlayOneShot(deathSfx);
        }
        UpdateHealthBar();
    }

    public void Kill()
    {
        currentHealth = 0;
    }

    public bool IsDead()
    {
        return isDead;
    }

    // Return true if died from damage, false otherwise
    public bool Damage(float damage, bool ignoreIframes = false)
    {
        if (isDead) return false;

        if (lastHit == -1 || DateTimeOffset.Now.ToUnixTimeMilliseconds() - lastHit >= iframesDurationMs || ignoreIframes)
        {
            currentHealth = Math.Max(0, currentHealth - (damage - (defense / damage)));
            lastHit = DateTimeOffset.Now.ToUnixTimeMilliseconds();

            // Show hurt sprite
            sprite.Inject(SpriteState.Hurt, 2);

            if (hurtSfx) audio.PlayOneShot(hurtSfx);
        }

        if (currentHealth <= 0) return true;
        return false;
    }

    public void BoostHealth(float value)
    {
        if (currentHealth == maxHealth) currentHealth += value;
        maxHealth += value;
    }

    public void Heal(float value)
    {
        currentHealth = Math.Min(maxHealth, currentHealth + value);
    }
    public void BoostDef(float value)
    {
        defense += value;
    }

    void UpdateHealthBar()
    {
        fill.sizeDelta = new Vector2(currentHealth / maxHealth * barWidth, fill.sizeDelta.y);
    }
}
