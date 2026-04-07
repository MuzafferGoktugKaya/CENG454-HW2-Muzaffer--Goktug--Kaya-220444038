using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 3, -8); // Uçağın ne kadar arkasında/üstünde duracak?
    public float smoothSpeed = 0.125f;
    public float minHeight = 2f;

    void Start()
    {

        target = GameObject.FindGameObjectWithTag("Player").transform;
    }

void LateUpdate()
{
    if (target == null) return;

    Vector3 desiredPosition = target.position + target.rotation * offset;
    
    // Yere çarpmasını engeller
    if (desiredPosition.y < minHeight) 
    {
        desiredPosition.y = minHeight;
    }

    Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
    transform.position = smoothedPosition;

    transform.LookAt(target);
}
}
