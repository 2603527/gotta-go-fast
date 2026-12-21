using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCombat : MonoBehaviour
{
    public SpriteManager player;
    public float atkDamage = 10f;

    void Update()
    {
        bool attacking = Mouse.current.leftButton.wasPressedThisFrame;

        // Attack if mouse pressed & animation finished
        if (attacking && !player.Is(SpriteState.Attack))
        {
            player.Attacking();
            player.RelinquishOnce(SpriteState.Attack);
            player.NextSet();
        }
    }
}
