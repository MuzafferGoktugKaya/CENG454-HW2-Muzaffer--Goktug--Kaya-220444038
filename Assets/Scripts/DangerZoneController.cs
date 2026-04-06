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
    [SerializeField] private float missileDelay = 5f; // Döküman: 5 saniye

    private GameObject activeMissile;
    private Coroutine activeCountdown;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. HUD Mesajını anında göster ve durumu güncelle (Task 2.2)
            if (examManager != null)
            {
                if (zoneAudio != null && !zoneAudio.isPlaying) 
            {
                zoneAudio.loop = true; // Bölgeden çıkana kadar çalması için
                zoneAudio.Play();
            }
                examManager.EnterDangerZone();
            }

            // 2. Geri sayımı başlat (Task 3.1)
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
            // 3. Durumu temizle (Task 2.2)

            if (zoneAudio != null) zoneAudio.Stop();

            if (examManager != null)
            {
                examManager.ExitDangerZone();
                
            }

            // 4. Geri sayımı iptal et (Ghost Missile önlemi - Task 2.3)
            if (activeCountdown != null)
            {
                StopCoroutine(activeCountdown);
                activeCountdown = null;
            }

            // 5. Aktif füzeyi yok et (Task 2.3)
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
            // Not: Füze kendi içindeki script ile uçağı takip etmeye başlayacaktır.
        }
        
        activeCountdown = null;
    }
}