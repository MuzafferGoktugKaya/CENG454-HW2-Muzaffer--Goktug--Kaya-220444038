using UnityEngine;
using System.Collections;

public class DangerZoneController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private FlightExamManager examManager;
    [SerializeField] private AudioSource zoneAudio;

    [Header("Settings")]
    [SerializeField] private float missileDelay = 5f;

    private GameObject activeMissile;
    private Coroutine activeCountdown;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (examManager != null)
            {
                if (zoneAudio != null && !zoneAudio.isPlaying) 
            {
                zoneAudio.loop = true;
                zoneAudio.Play();
            }
                examManager.EnterDangerZone();
            }

            if (activeCountdown == null)
            {
                activeCountdown = StartCoroutine(LaunchCountdown(other.transform));
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (zoneAudio != null) zoneAudio.Stop();

            if (examManager != null)
            {
                examManager.ExitDangerZone();
                
            }

            if (activeCountdown != null)
            {
                StopCoroutine(activeCountdown);
                activeCountdown = null;
            }

            if (activeMissile != null)
            {
                Destroy(activeMissile);
            }
        }
    }

    private IEnumerator LaunchCountdown(Transform target)
    {
        yield return new WaitForSeconds(missileDelay);

        if (missilePrefab != null && spawnPoint != null)
        {
            activeMissile = Instantiate(missilePrefab, spawnPoint.position, spawnPoint.rotation);
        }
        
        activeCountdown = null;
    }
}