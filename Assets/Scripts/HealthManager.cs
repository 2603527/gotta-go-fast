using System;
using UnityEngine;
using UnityEngine.UI;

public class HealthManager : MonoBehaviour
{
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

    void Start()
    {
        background = healthBar.transform.Find("Background").GetComponent<Image>();
        fill = background.transform.Find("Fill").GetComponent<Image>().GetComponent<RectTransform>();
        currentHealth = maxHealth;

        barWidth = background.GetComponent<RectTransform>().rect.width;
    }

    void Update()
    {
        if (currentHealth <= 0) isDead = true;
        UpdateHealthBar();
    }

    public bool IsDead()
    {
        return isDead;
    }

    public void Damage(float damage, bool ignoreIframes = false)
    {
        if (lastHit == -1 || DateTimeOffset.Now.ToUnixTimeMilliseconds() - lastHit >= iframesDurationMs || ignoreIframes)
        {
            currentHealth = Math.Max(0, currentHealth - damage);
            lastHit = DateTimeOffset.Now.ToUnixTimeMilliseconds();
        }
    }

    void UpdateHealthBar()
    {
        fill.sizeDelta = new Vector2(currentHealth / maxHealth * barWidth, fill.sizeDelta.y);
    }
}
