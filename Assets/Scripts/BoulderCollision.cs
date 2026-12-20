using UnityEngine;

public class BoulderCollision : MonoBehaviour
{
    public PlayerConfig player;
    public Collider2D boulder;
    public bool disable = false;
    private bool gameOver = false;
    void Start()
    {
    }

    void Update()
    {
        if (disable || gameOver || player.IsDead()) return;

        gameOver = boulder && GetComponent<Collider2D>().IsTouching(boulder);
        // End game if hit by boulder
        if (gameOver)
        {
            player.Die();
        }
    }
}
