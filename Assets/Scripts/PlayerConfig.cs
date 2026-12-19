using UnityEngine;

public class PlayerConfig : MonoBehaviour
{
    public Vector3 startPos = new Vector3(0, 0, 0);

    void Start()
    {
        transform.position = (startPos + new Vector3(0, 3, 0));
    }

    void Update()
    {

    }
}
