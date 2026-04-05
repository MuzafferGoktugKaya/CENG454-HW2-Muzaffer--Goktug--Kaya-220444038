using UnityEngine;

public class MissileHoming : MonoBehaviour
{
    public Transform target;
    [SerializeField] private float speed = 15f;
    [SerializeField] private float rotationSpeed = 10f; // Dönüş hızını biraz artırdım, daha çevik olsun

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) target = player.transform;
    }

    void Update()
    {
        if (target == null) return;

        //y eksenini bulur ve burnu ona döner
        Vector3 direction = target.position - transform.position;

        // 2. Eğer hedef çok yakınsa yönelmeyi durdur (Titreşimi önlemek için)
        if (direction.sqrMagnitude < 0.1f) return;

        // Quaternion.LookRotation, objenin Z eksenini (Mavi ok) hedefe çevirir.
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }
}