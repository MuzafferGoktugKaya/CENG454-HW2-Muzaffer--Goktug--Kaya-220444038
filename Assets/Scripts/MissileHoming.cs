using UnityEngine;

public class MissileHoming : MonoBehaviour
{
    public Transform target;
    [SerializeField] private float speed = 15f;
    [SerializeField] private float rotationSpeed = 10f;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) target = player.transform;
    }

    void Update()
    {
        if (target == null) return;

        Vector3 direction = target.position - transform.position;
        if (direction.sqrMagnitude < 0.1f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        targetRotation *= Quaternion.Euler(90, 0, 0);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }
}