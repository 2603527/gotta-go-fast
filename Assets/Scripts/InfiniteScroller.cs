using System.Collections.Generic;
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
        posY = player.startPos.y - yOffset;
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
            // Create a new obj starting at the camera's X position
            GameObject obj = Instantiate(prefab);

            if (!leftCover)
            {
                obj.transform.position = new Vector3(
                    cameraX,
                    posY,
                    player.transform.position.z
                );
            }
            else
            {
                obj.transform.position = new Vector3(
                    cameraX,
                    posY,
                    player.transform.position.z
                );
            }

            objects.Add(obj);
        }
    }
}
