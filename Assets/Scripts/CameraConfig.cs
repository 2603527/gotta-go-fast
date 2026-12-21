using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraConfig : MonoBehaviour
{
    private Camera self;
    public Vector3 startPos = new Vector3(0, 0, 0);

    void Awake()
    {
        self = GetComponent<Camera>();
    }

    public float RightPos()
    {
        float cameraX = transform.position.x;
        float cameraSize = self.orthographicSize * 2 * self.aspect;
        return cameraX + cameraSize / 2;
    }
    public float LeftPos()
    {
        float cameraX = transform.position.x;
        float cameraSize = self.orthographicSize * 2 * self.aspect;
        return cameraX - cameraSize / 2;
    }

    public float Size()
    {
        return self.orthographicSize * 2 * self.aspect;
    }
}
