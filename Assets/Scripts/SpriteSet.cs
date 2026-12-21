using System.Collections.Generic;
using UnityEngine;

public class SpriteSet : MonoBehaviour
{
    public int index = 0;
    public SpriteState state;
    public List<Sprite> sprites = new List<Sprite>();
    public float duration = 0f;
}