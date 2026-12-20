using UnityEngine;

public class Logger : MonoBehaviour
{
    private float timer;

    public void Log()
    {
        
    }
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 1f)
        {
            Debug.Log("Once per second");
            timer = 0f;
        }
    }
}
