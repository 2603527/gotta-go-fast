using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum PlayerStat { Def, Atk, Health, Kills, Coins }
public class StatsManager : MonoBehaviour
{
    public TextMeshProUGUI defense;
    public TextMeshProUGUI health;
    public TextMeshProUGUI kills;
    public TextMeshProUGUI coins;
    public TextMeshProUGUI atk;

    public void SetStat(PlayerStat stat, float value)
    {
        TextMeshProUGUI text;

        switch (stat)
        {
            case PlayerStat.Def: text = defense; break;
            case PlayerStat.Atk: text = atk; break;
            case PlayerStat.Coins: text = coins; break;
            case PlayerStat.Kills: text = kills; break;
            case PlayerStat.Health: text = health; break;
            default: throw new System.Exception("Unhandled player stat value"); break;
        }

        text.text = value.ToString();
    }
}