
using System.Collections.Generic;
using UnityEngine;

public class InfiniteBackground : MonoBehaviour
{
    public Camera camera;
    public PlayerConfig player;
    public GameObject bgObject;
    public float cameraBuffer = 15f;
    // Percentage chance of deleting all unused backgrounds per frame
    public float purgeLottery = 2f;
    private List<GameObject> backgrounds = new List<GameObject>();
    private float bgWidth;
    private float bgY;
    void Start()
    {
        bgWidth = bgObject.GetComponent<SpriteRenderer>().bounds.size.x;
        bgY = player.StartPos().y;
    }

    void Update()
    {
        float cameraX = camera.transform.position.x;
        float cameraSize = camera.orthographicSize * 2 * camera.aspect;

        float cameraLeft = cameraX - cameraSize / 2;
        float cameraRight = cameraX + cameraSize / 2;

        // Purge unused backgrounds
        if (Random.Range(0, 100) <= purgeLottery)
        {
            for (int i = backgrounds.Count - 1; i >= 0; i--)
            {
                GameObject background = backgrounds[i];

                // Check if the background is no longer visible in the camera
                bool outOfCamera = background.transform.position.x - (bgWidth / 2) > cameraRight || background.transform.position.x + (bgWidth / 2) < cameraLeft;

                if (outOfCamera)
                {
                    Destroy(background);
                    backgrounds.RemoveAt(i);
                }
            }
        }

        // Check that the current background extends to the end of the camera 
        bool leftCover = false;
        bool rightCover = false;

        foreach (GameObject background in backgrounds)
        {
            // Check if the background extends the full length of the camera
            if (leftCover == false) leftCover = background.transform.position.x + (bgWidth / 2) >= cameraX + cameraBuffer;
            if (rightCover == false) rightCover = background.transform.position.x - (bgWidth / 2) <= cameraX + cameraBuffer;
        }

        Debug.Log("Left cover: " + leftCover);
        Debug.Log("right cover: " + rightCover);

        if (!leftCover || !rightCover)
        {
            // Create a new background starting at the camera's X position
            GameObject background = Instantiate(bgObject);

            if (!leftCover)
            {
                background.transform.position = new Vector3(
                    cameraX + (bgWidth / 2),
                    bgY,
                    player.transform.position.z
                );
            }
            else
            {
                background.transform.position = new Vector3(
                    cameraX - bgWidth,
                    bgY,
                    player.transform.position.z
                );
            }

            backgrounds.Add(background);
        }
    }
}
