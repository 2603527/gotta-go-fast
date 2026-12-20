using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// In order of priority
public enum PlayerSpriteState { Idle, Run, Jump, Attack, Die }

public class PlayerSprite : MonoBehaviour
{
    public List<PlayerSpriteSet> spriteSets = new List<PlayerSpriteSet>();

    // Which set to play for the current state
    private int setIndex = 0;

    // State the player must be in to relinquish once animation ends
    private PlayerSpriteState? relinquishFor;
    // State player must be in to freeze
    private PlayerSpriteState? frozenFor;
    // State player must be in to freeze once animation ends
    private PlayerSpriteState? shouldFreezeFor;
    private bool frozen = false;
    private bool shouldFreeze = false;
    private int spriteIndex = 0;
    // Current anim state
    private PlayerSpriteState state;
    private SpriteRenderer sprite;
    // States that should be overriden if they are the current state
    private List<PlayerSpriteState> relinquishedStates = new List<PlayerSpriteState>();
    // Infinite loop for setting the current sprite
    private Coroutine coroutine;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();

        coroutine = StartCoroutine(SetSpritesInternal());
    }

    PlayerSpriteSet SpriteSet(PlayerSpriteState s, int idx)
    {
        return spriteSets.Where(i => i.state == s && i.index == idx).ToList().First();
    }

    public bool Is(PlayerSpriteState s)
    {
        return s == state;
    }
    public void Override(PlayerSpriteState trample, PlayerSpriteState target, float timeout = 0f)
    {
        SetState(target, timeout, trample == state);
    }
    public void Running(float timeout = 0f)
    {
        SetState(PlayerSpriteState.Run, timeout);
    }
    public void Attacking(float timeout = 0f)
    {
        SetState(PlayerSpriteState.Attack, timeout);
    }
    public void Die(float timeout = 0f)
    {
        SetState(PlayerSpriteState.Die, timeout);
    }
    public void Idle(float timeout = 0f)
    {
        SetState(PlayerSpriteState.Idle, timeout);
    }
    public void Jumping(float timeout = 0f)
    {
        SetState(PlayerSpriteState.Jump, timeout);
    }

    // Relinquish once the animation has played once
    public void RelinquishOnce(PlayerSpriteState s)
    {
        relinquishFor = s;
    }

    // Freeze once the animation has played once
    public void FreezeOnceFor(PlayerSpriteState s)
    {
        shouldFreeze = true;
        shouldFreezeFor = s;
    }
    public void UnfreezeFor(PlayerSpriteState s)
    {
        if (frozenFor == s && frozen)
        {
            frozenFor = null;
            frozen = false;
        }
    }
    public void FreezeFor(PlayerSpriteState s)
    {
        if (s == state)
        {
            frozenFor = s;
            frozen = true;
        }
    }
    public void Unfreeze()
    {
        frozen = false;
    }
    public void Relinquish(PlayerSpriteState s)
    {
        if (relinquishedStates.IndexOf(s) == -1)
        {
            relinquishedStates.Add(s);
        }
    }

    IEnumerator SetState_(PlayerSpriteState s, float timeout = 0f, bool force = false)
    {
        Debug.Log("State: " + state);

        // Only set state if higher priority or explicitly relinquished/forced
        if (s != state && ((int)s > (int)state || relinquishedStates.Contains(state) || force))
        {
            // Remove from relinquished list when used
            if (relinquishedStates.IndexOf(s) != -1) relinquishedStates.RemoveAt(relinquishedStates.IndexOf(s));

            Debug.Log("Setting state: " + state);
            yield return new WaitForSeconds(timeout);
            spriteIndex = 0;
            state = s;

            if (coroutine != null) StopCoroutine(coroutine);
            coroutine = StartCoroutine(SetSpritesInternal());
        }
    }

    void SetState(PlayerSpriteState s, float timeout = 0f, bool force = false)
    {
        StartCoroutine(SetState_(s, timeout, force));
    }

    IEnumerator SetSpritesInternal()
    {
        while (true)
        {
            PlayerSpriteSet set = SpriteSet(state, setIndex);

            // Loop through sprites for animation effect
            List<Sprite> sprites = set.sprites;
            float duration = set.duration;

            if (!frozen || frozenFor != state)
            {
                if (sprites.Count > 0) sprite.sprite = sprites[spriteIndex == 0 ? spriteIndex : spriteIndex % sprites.Count];
                spriteIndex++;
            }

            // Wait between each sprite change
            yield return new WaitForSeconds(duration / Math.Max(sprites.Count, 1));

            // Call animation end hook
            if (spriteIndex >= sprites.Count) OnAnimationEnd();
        }
    }

    void OnAnimationEnd()
    {
        if (shouldFreeze && shouldFreezeFor == state)
        {
            frozenFor = state;
            frozen = true;
            shouldFreeze = false;
        }

        if (relinquishFor != null && state == relinquishFor)
        {
            Relinquish(state);
        }
    }
}
