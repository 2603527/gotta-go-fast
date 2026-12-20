using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    public PlayerSprite player;

    void Start()
    {
    }

    void Update()
    {
        bool attacking = Mouse.current.leftButton.wasPressedThisFrame;

        // Attack if mouse pressed & animation finished
        if (attacking && !player.Is(PlayerSpriteState.Attack))
        {
            player.Attacking();
            player.RelinquishOnce(PlayerSpriteState.Attack);
        }
    }
}
