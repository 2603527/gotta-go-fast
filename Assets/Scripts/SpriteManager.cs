using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// In order of priority
public enum SpriteState { Idle, Run, Jump, Attack, Hurt, Die }

public class SpriteManager : MonoBehaviour
{
    public List<SpriteSet> spriteSets = new List<SpriteSet>();

    // Which set to play for the current state
    private int setIndex = 0;

    // Interrupt current state with sprite from another state
    private SpriteState? injected;
    private int injectFrames = -1;
    // State object must be in to relinquish once animation ends
    private SpriteState? relinquishFor;
    // State object must be in to freeze
    private SpriteState? frozenFor;
    // State object must be in to freeze once animation ends
    private SpriteState? shouldFreezeFor;
    private bool frozen = false;
    private bool shouldFreeze = false;
    private int spriteIndex = 0;
    // Current anim state
    private SpriteState state;
    private SpriteRenderer sprite;
    // States that should be overriden if they are the current state
    private List<SpriteState> relinquishedStates = new List<SpriteState>();
    // Infinite loop for setting the current sprite
    private Coroutine coroutine;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();

        coroutine = StartCoroutine(SetSpritesInternal());
    }

    SpriteSet SpriteSet(SpriteState s, int idx)
    {
        List<SpriteSet> sets = spriteSets.Where(i => i.state == s).ToList();
        SpriteSet result = sets.ElementAt(idx == 0 ? idx : idx % sets.Count);
        if (result == null) return sets.First();
        else return result;
    }

    public bool Is(SpriteState s)
    {
        return s == state;
    }
    public void Override(SpriteState trample, SpriteState target, float timeout = 0f)
    {
        SetState(target, timeout, trample == state);
    }
    public void Running(float timeout = 0f)
    {
        SetState(SpriteState.Run, timeout);
    }
    public void Hurt(float timeout = 0f)
    {
        SetState(SpriteState.Hurt, timeout);
    }
    public void Attacking(float timeout = 0f)
    {
        SetState(SpriteState.Attack, timeout);
    }
    public void Die(float timeout = 0f)
    {
        SetState(SpriteState.Die, timeout);
    }
    public void Idle(float timeout = 0f)
    {
        SetState(SpriteState.Idle, timeout);
    }
    public void Jumping(float timeout = 0f)
    {
        SetState(SpriteState.Jump, timeout);
    }

    public float SpriteProgression()
    {
        return (spriteIndex + 1) / SpriteSet(state, setIndex).sprites.Count;
    }

    public void NextSet()
    {
        setIndex++;
    }

    public float AnimDuration()
    {
        return SpriteSet(state, setIndex).duration;
    }

    // Relinquish once the animation has played once
    public void RelinquishOnce(SpriteState s, bool checkEquivalence = false)
    {
        if (s == state || !checkEquivalence)
        {
            relinquishFor = s;
        }
    }
    public void Inject(SpriteState s, int frames = 1)
    {
        injected = s;
        injectFrames = frames;
    }
    // Freeze once the animation has played once
    public void FreezeOnceFor(SpriteState s)
    {
        shouldFreeze = true;
        shouldFreezeFor = s;
    }
    public void UnfreezeFor(SpriteState s)
    {
        if (frozenFor == s && frozen)
        {
            frozenFor = null;
            frozen = false;
        }
    }
    public void FreezeFor(SpriteState s)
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
    public void Relinquish(SpriteState s)
    {
        if (relinquishedStates.IndexOf(s) == -1)
        {
            relinquishedStates.Add(s);
        }
    }

    IEnumerator SetState_(SpriteState s, float timeout = 0f, bool force = false)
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

    void SetState(SpriteState s, float timeout = 0f, bool force = false)
    {
        StartCoroutine(SetState_(s, timeout, force));
    }

    IEnumerator SetSpritesInternal()
    {
        while (true)
        {
            if (injected != null && injectFrames <= 0) injected = null;

            SpriteSet set = SpriteSet(state, setIndex);

            // Loop through sprites for animation effect
            List<Sprite> sprites = set.sprites;
            float duration = set.duration;

            Sprite newSprite;
            if (injected != null) newSprite = SpriteSet(injected ?? state, 0).sprites.First();
            else newSprite = sprites[spriteIndex == 0 ? spriteIndex : spriteIndex % sprites.Count];

            if (!frozen || frozenFor != state)
            {
                if (sprites.Count > 0) sprite.sprite = newSprite;
                spriteIndex++;
            }

            // Wait between each sprite change
            yield return new WaitForSeconds(duration / Math.Max(sprites.Count, 1));

            // Call animation end hook
            if (spriteIndex >= sprites.Count) OnAnimationEnd();

            // Reduce injection duration
            if (injectFrames >= 0) injectFrames--;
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
