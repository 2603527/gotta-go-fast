using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    public Camera mainCamera;
    public Transform player;
    public float smoothSpeed = 10f;
    public Vector3 offset = new Vector3(0, 0.5f, -1);

    public float normalZoom = 5f;
    public float playerZoom = 3f;
    public float zoomSpeed = 10f;
    public float zoomDistance = 5f;


    void LateUpdate()
    {
        if (player == null) return;

        Vector3 targetPosition = player.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        float targetZoom = distance < zoomDistance
            ? playerZoom
            : normalZoom;

        mainCamera.orthographicSize = Mathf.Lerp(
            mainCamera.orthographicSize,
            targetZoom,
            zoomSpeed * Time.deltaTime
        );
    }
}
