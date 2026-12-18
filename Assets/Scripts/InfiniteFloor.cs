
using UnityEngine;

public class InfiniteFloor : MonoBehaviour
{
    public Transform player;
    public Transform floor1;
    public Transform floor2;

    public float cameraBuffer = 2f;

    private float floorWidth;
    private float floorY;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        floorWidth = floor1.GetComponent<SpriteRenderer>()
                           .bounds.size.x;

        floorY = floor1.position.y;
    }

    void Update()
    {
        float cameraHalfWidth =
            mainCamera.orthographicSize *
            mainCamera.aspect;

        float cameraLeft =
            mainCamera.transform.position.x - cameraHalfWidth;

        float cameraRight =
            mainCamera.transform.position.x + cameraHalfWidth;

        // Find leftmost and rightmost floors
        Transform left = floor1.position.x <
                         floor2.position.x
                         ? floor1 : floor2;

        Transform right = left == floor1
                          ? floor2 : floor1;

        // Reposition left floor only when completely
        // outside the camera's left edge + buffer
        if (left.position.x + floorWidth / 2 <
            cameraLeft - cameraBuffer)
        {
            left.position = new Vector3(
                right.position.x + floorWidth,
                floorY,
                left.position.z
            );
        }

        // Reposition right floor only when completely
        // outside the camera's right edge + buffer
        if (right.position.x - floorWidth / 2 >
            cameraRight + cameraBuffer)
        {
            right.position = new Vector3(
                left.position.x - floorWidth,
                floorY,
                right.position.z
            );
        }
    }
}
