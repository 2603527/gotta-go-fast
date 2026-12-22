using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

public class PropManager : MonoBehaviour
{
    public CameraConfig camera;
    public List<Sprite> props = new List<Sprite>();
    private List<GameObject> created = new List<GameObject>();
    private float[] secondsBetweenSpawn = { 0.8f, 2 };
    public PlayerConfig player;
    public Vector3 scale = new Vector3(0f, 0f, 0f);
    private Coroutine coroutine;
    void Start()
    {
        coroutine = StartCoroutine(SpawnProps());
    }

    IEnumerator SpawnProps()
    {
        while (true)
        {
            if (props.Count == 0 || !player) yield return 0;

            Sprite sprite = props[Random.Range(0, props.Count)];
            GameObject prop = new GameObject("prop-" + created.Count);

            prop.transform.localScale += scale;
            prop.AddComponent<SpriteRenderer>();
            prop.GetComponent<SpriteRenderer>().sprite = sprite;
            prop.GetComponent<SpriteRenderer>().sortingOrder = -1;

            float groundY = player.StartPos().y;
            prop.transform.position = new Vector3(
                camera.RightPos() - prop.GetComponent<SpriteRenderer>().bounds.min.x,
                groundY,
                0f
            );

            // Move the prop so the bottom of its world-space bounds sits at groundY.
            prop.transform.position += Vector3.up * (groundY - (float)(prop.GetComponent<SpriteRenderer>().bounds.min.y / 1.5));

            created.Add(prop);

            // Remove oldest prop once past 10
            if (created.Count >= 10)
            {
                GameObject doomed = created[0];
                Destroy(doomed);
                created.RemoveAt(0);
            }

            yield return new WaitForSeconds(Random.Range(secondsBetweenSpawn[0], secondsBetweenSpawn[1]));
        }
    }
}
