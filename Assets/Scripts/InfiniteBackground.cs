
using Unity.VisualScripting;
using UnityEngine;

public class InfiniteBackground : MonoBehaviour
{
    public Transform player;
    public Transform background1;
    public Transform background2;

    private float backgroundWidth;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        backgroundWidth = background1.GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
        float cameraWidth =
            mainCamera.orthographicSize *
            mainCamera.aspect * 2f;

        // Find the leftmost and rightmost backgrounds
        Transform left = background1.position.x <
                         background2.position.x
                         ? background1 : background2;

        Transform right = left == background1
                          ? background2 : background1;

        // Player moves right
        if (player.position.x - cameraWidth / 2 >
            left.position.x + backgroundWidth / 2)
        {
            left.position = new Vector3(
                right.position.x + backgroundWidth,
                left.position.y,
                left.position.z
            );
        }

        // Player moves left
        if (player.position.x + cameraWidth / 2 <
            right.position.x - backgroundWidth / 2)
        {
            right.position = new Vector3(
                left.position.x - backgroundWidth,
                right.position.y,
                right.position.z
            );
        }
    }
}
