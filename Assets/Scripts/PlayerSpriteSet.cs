using System.Collections.Generic;
using UnityEngine;

public class PlayerSpriteSet : MonoBehaviour
{
    public int index = 0;
    public PlayerSpriteState state;
    public List<Sprite> sprites = new List<Sprite>();
    public float duration = 0f;
}