using UnityEngine;

public class CameraGazeDebug : MonoBehaviour
{
    void Update()
    {
        Debug.DrawRay(
            transform.position,
            transform.forward * 10f,
            Color.green
        );
    }
}
