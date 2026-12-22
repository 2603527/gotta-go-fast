using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    public CameraConfig camera;
    public List<GameObject> enemies = new List<GameObject>();
    private List<GameObject> created = new List<GameObject>();
    public float secondsBetweenSpawns = 5f;
    public PlayerConfig player;

    void Start()
    {
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        while (true)
        {
            if (enemies.Count == 0 || !player) yield return 0;

            GameObject enemy = Instantiate(enemies[Random.Range(0, enemies.Count)]);

            // Spawn enemy at edge of camera
            enemy.transform.position = new Vector3(Random.Range(0, 1) <= 0.5 ? camera.RightPos() : camera.LeftPos(), player.StartPos().y + (enemy.GetComponent<SpriteRenderer>().bounds.size.y / 2), 0);

            created.Add(enemy);

            // Destroy enemies who are outside the camera
            for (int i = created.Count - 1; i >= 0; i--)
            {
                GameObject obj = created[i];
                if (obj.transform.position.x < camera.LeftPos())
                {
                    Destroy(obj);
                    created.RemoveAt(i);
                }
            }

            yield return new WaitForSeconds(secondsBetweenSpawns);
        }
    }
}
