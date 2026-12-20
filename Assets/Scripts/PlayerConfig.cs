using UnityEngine;

public class PlayerConfig : MonoBehaviour
{
    public Vector3 startPos = new Vector3(0, 0, 0);
    public PlayerSprite sprite;
    private bool isDead = false;
    public float health = 100f;

    void Start()
    {
        transform.position = startPos + new Vector3(0, 3, 0);
    }

    void Update()
    {

    }

    public void Die()
    {
        if (IsDead()) return;

        isDead = true;
        sprite.Die();
    }

    public bool IsDead()
    {
        return isDead;
    }
}
