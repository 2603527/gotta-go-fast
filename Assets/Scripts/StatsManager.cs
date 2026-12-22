using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum PlayerStat { Def, Atk, Health, Kills, Coins }
public class StatsManager : MonoBehaviour
{
    public TextMeshProUGUI defense;
    public TextMeshProUGUI health;
    public TextMeshProUGUI kills;
    public TextMeshProUGUI coins;
    public TextMeshProUGUI atk;
    public AudioClip increaseSfx;
    public GameObject increaseAlert;
    private TextMeshProUGUI statIncreaseText;
    private Image statIncreaseIcon;
    public List<Sprite> icons = new List<Sprite>();
    public float alertDuration = 3f;
    private Coroutine hideAlert;

    void Awake()
    {
        statIncreaseText = increaseAlert.transform.Find("StatText").GetComponent<TextMeshProUGUI>();
        statIncreaseIcon = increaseAlert.transform.Find("StatIcon").GetComponent<Image>();
    }

    TextMeshProUGUI TextFromStat(PlayerStat stat)
    {
        TextMeshProUGUI text;

        switch (stat)
        {
            case PlayerStat.Def: text = defense; break;
            case PlayerStat.Atk: text = atk; break;
            case PlayerStat.Coins: text = coins; break;
            case PlayerStat.Kills: text = kills; break;
            case PlayerStat.Health: text = health; break;
            default: throw new System.Exception("Unhandled player stat value");
        }

        return text;
    }

    Sprite IconFromStat(PlayerStat stat)
    {
        Sprite sprite;

        switch (stat)
        {
            case PlayerStat.Def: sprite = icons.Find(i => i.name.ToLower().Contains("def")); break;
            case PlayerStat.Atk: sprite = icons.Find(i => i.name.ToLower().Contains("atk")); break;
            case PlayerStat.Coins: sprite = icons.Find(i => i.name.ToLower().Contains("coins")); break;
            case PlayerStat.Kills: sprite = icons.Find(i => i.name.ToLower().Contains("kills")); break;
            case PlayerStat.Health: sprite = icons.Find(i => i.name.ToLower().Contains("health")); break;
            default: throw new System.Exception("Unhandled player stat value");
        }

        return sprite;
    }

    public void SetStat(PlayerStat stat, float value)
    {
        TextFromStat(stat).text = value.ToString();
    }

    IEnumerator HideIncreaseAlert()
    {
        // Hide alert after 3 seconds
        yield return new WaitForSeconds(alertDuration);
        increaseAlert.SetActive(false);
        // Set coroutine to null
        hideAlert = null;
    }
    public void StatIncreaseAlert(PlayerStat stat, float value)
    {
        // Ensure alert is shown
        increaseAlert.SetActive(true);

        // Set alert text & sprite
        statIncreaseText.text = "+" + value.ToString() + " " + stat.ToString();
        statIncreaseIcon.sprite = IconFromStat(stat);

        // Play sfx
        if (increaseSfx) GetComponent<AudioSource>().PlayOneShot(increaseSfx);

        // Start coroutine to hide alert
        if (hideAlert != null) StopCoroutine(hideAlert);
        hideAlert = StartCoroutine(HideIncreaseAlert());
    }
}