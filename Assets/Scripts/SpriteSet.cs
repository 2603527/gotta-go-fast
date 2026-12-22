using System.Collections.Generic;
using UnityEngine;

public class SpriteSet : MonoBehaviour
{
    public int index = 0;
    public List<Sprite> sprites = new List<Sprite>();
    public float duration = 0f;
    public SpriteState state;

    // Override state using name to avoid it changing whenever re-ordering
    void Awake()
    {
        if (name.Contains("Attack")) state = SpriteState.Attack;
        if (name.Contains("Die")) state = SpriteState.Die;
        if (name.Contains("Idle")) state = SpriteState.Idle;
        if (name.Contains("Jump")) state = SpriteState.Jump;
        if (name.Contains("Run")) state = SpriteState.Run;
        if (name.Contains("Hurt")) state = SpriteState.Hurt;
    }
}