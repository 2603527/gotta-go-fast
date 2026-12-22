
using System.Collections.Generic;
using UnityEngine;

public class InfiniteFloor : MonoBehaviour
{
    public Camera camera;
    public PlayerConfig player;
    public GameObject upper;
    public Sprite lower;
    public float cameraBuffer = 15f;
    // Percentage chance of deleting all unused floors per frame
    public float purgeLottery = 2f;
    private List<GameObject> floors = new List<GameObject>();
    private float floorWidth;
    private float floorY;


    void Start()
    {
        floorWidth = upper.GetComponent<SpriteRenderer>().bounds.size.x;
        floorY = player.StartPos().y;
    }

    void Update()
    {
        float cameraX = camera.transform.position.x;
        float cameraSize = camera.orthographicSize * 2 * camera.aspect;

        float cameraLeft = cameraX - cameraSize / 2;
        float cameraRight = cameraX + cameraSize / 2;

        // Purge unused floors
        if (Random.Range(0, 100) <= purgeLottery)
        {
            for (int i = floors.Count - 1; i >= 0; i--)
            {
                GameObject floor = floors[i];

                // Check if the floor is no longer visible in the camera
                bool outOfCamera = floor.transform.position.x - (floorWidth / 2) > cameraRight || floor.transform.position.x + (floorWidth / 2) < cameraLeft;

                if (outOfCamera)
                {
                    Destroy(floor);
                    floors.RemoveAt(i);
                }
            }
        }

        // Check that the current floor extends to the end of the camera 
        bool leftCover = false;
        bool rightCover = false;

        foreach (GameObject floor in floors)
        {
            // Check if the floor extends the full length of the camera
            float floorLeft = floor.transform.position.x - (floorWidth / 2);
            float floorRight = floor.transform.position.x + (floorWidth / 2);

            if (floorLeft <= cameraLeft && floorRight >= cameraLeft) leftCover = true;

            if (floorLeft <= cameraRight && floorRight >= cameraRight) rightCover = true;
        }

        if (!leftCover || !rightCover)
        {
            // Create a new floor starting at the camera's X position
            GameObject floor = Instantiate(upper);

            if (!leftCover)
            {
                floor.transform.position = new Vector3(
                    cameraX,
                    floorY,
                    player.transform.position.z
                );
            }
            else
            {
                floor.transform.position = new Vector3(
                    cameraX - floorWidth,
                    floorY,
                    player.transform.position.z
                );
            }

            floors.Add(floor);
        }
    }
}
