using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InfiniteScroller : MonoBehaviour
{
    public Camera camera;
    public PlayerConfig player;
    public GameObject prefab;
    public float cameraBuffer = 15f;

    public float yOffset = 0f;
    // Percentage chance of deleting all unused objects per frame
    public float purgeLottery = 2f;
    private List<GameObject> objects = new List<GameObject>();
    private float prefabWidth;
    private float posY;
    void Start()
    {
        prefabWidth = prefab.GetComponent<SpriteRenderer>().bounds.size.x;
        posY = player.StartPos().y - yOffset;
    }

    void Update()
    {
        float cameraX = camera.transform.position.x;
        float cameraSize = camera.orthographicSize * 2 * camera.aspect;

        float cameraLeft = cameraX - cameraSize / 2;
        float cameraRight = cameraX + cameraSize / 2;

        // Purge unused objects
        if (Random.Range(0, 100) <= purgeLottery)
        {
            for (int i = objects.Count - 1; i >= 0; i--)
            {
                GameObject obj = objects[i];

                // Check if the obj is no longer visible in the camera
                bool outOfCamera = obj.transform.position.x - (prefabWidth / 2) > cameraRight || obj.transform.position.x + (prefabWidth / 2) < cameraLeft;

                if (outOfCamera)
                {
                    Destroy(obj);
                    objects.RemoveAt(i);
                }
            }
        }

        // Check that the current object extends to the end of the camera 
        bool leftCover = false;
        bool rightCover = false;

        foreach (GameObject obj in objects)
        {
            if (leftCover == false) leftCover = obj.transform.position.x + (prefabWidth / 2) >= cameraX + cameraBuffer;
            if (rightCover == false) rightCover = obj.transform.position.x - (prefabWidth / 2) <= cameraX - cameraBuffer;
        }

        if (!leftCover || !rightCover)
        {
            if (objects.Count == 0)
            {
                GameObject obj = Instantiate(prefab);
                obj.transform.position = new Vector3(cameraX, posY, player.transform.position.z);
                objects.Add(obj);
            }
            else
            {
                float leftmostX = objects.Min(o => o.transform.position.x);
                float rightmostX = objects.Max(o => o.transform.position.x);

                float leftEdge = leftmostX - prefabWidth / 2f;
                float rightEdge = rightmostX + prefabWidth / 2f;

                bool coversLeft = leftEdge <= cameraLeft - cameraBuffer;
                bool coversRight = rightEdge >= cameraRight + cameraBuffer;

                if (!coversLeft || !coversRight)
                {
                    GameObject obj = Instantiate(prefab);

                    float newX = !coversLeft
                        ? leftmostX - prefabWidth
                        : rightmostX + prefabWidth;

                    obj.transform.position = new Vector3(
                        newX,
                        posY,
                        player.transform.position.z
                    );

                    objects.Add(obj);
                }
            }

        }
    }
}
