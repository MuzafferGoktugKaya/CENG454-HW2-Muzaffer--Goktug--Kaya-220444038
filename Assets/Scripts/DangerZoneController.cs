using UnityEngine;

public class DangerZoneController : MonoBehaviour
{
    public GameObject missilePrefab;
    public Transform spawnPoint;
    private bool hasLaunched = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasLaunched)
        {
            GameObject newMissile = Instantiate(missilePrefab, spawnPoint.position, spawnPoint.rotation);
            newMissile.transform.LookAt(other.transform);
            hasLaunched = true;
            Debug.Log("Entered a Dangerous Zone! Missile Launched!");
        }
    }
}