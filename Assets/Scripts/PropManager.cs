using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class PropManager : MonoBehaviour
{
    public Camera camera;
    public List<Sprite> props = new List<Sprite>();
    private List<GameObject> created = new List<GameObject>();
    private int lastCreated = -1;
    private int[] intervalRange = { 10, 20 };
    public PlayerConfig player;
    private int frames;
    void Start()
    {

    }

    void Update()
    {
        float cameraX = camera.transform.position.x;
        float cameraSize = camera.orthographicSize * 2 * camera.aspect;
        float cameraRight = cameraX + cameraSize / 2;

        frames++;
        if (props.Count == 0 || !player) return;

        if (lastCreated == -1 || ((frames - lastCreated) / 60) >= Random.Range(intervalRange[0], intervalRange[1]))
        {
            Sprite sprite = props[Random.Range(0, props.Count)];
            GameObject prop = new GameObject("prop-" + created.Count);
            prop.AddComponent<SpriteRenderer>();
            prop.GetComponent<SpriteRenderer>().sprite = sprite;
            prop.GetComponent<SpriteRenderer>().sortingOrder = -1;

            created.Append(Instantiate(prop, new Vector3(cameraRight + Random.Range(0, 20), player.startPos.y, 0f), Quaternion.identity));

            lastCreated = frames;
        }

        // Remove oldest prop once past 10
        if (created.Count >= 10)
        {
            GameObject doomed = created[created.Count - 1];
            Destroy(doomed);
            created.RemoveAt(created.Count - 1);
        }
    }
}
