using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;  
    public float smoothSpeed = 0.125f;  
    public Vector3 offset;  

    private void LateUpdate()
    {
        Vector3 desiredPosition = player.position + offset;
        if (desiredPosition.y < -4)
        {
            desiredPosition.y = -4;  
        }
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
    }
}
