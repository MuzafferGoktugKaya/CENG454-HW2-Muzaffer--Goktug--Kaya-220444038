using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlaneCollision : MonoBehaviour
{
    [SerializeField] private AudioSource explosionAudio;
    private bool isDead = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.Contains("Landing") || collision.gameObject.CompareTag("LandingArea"))
        {
            return; 
        }

        if (!isDead && (collision.gameObject.CompareTag("Terrain") || collision.gameObject.name.Contains("Terrain") || collision.gameObject.CompareTag("Missile")))
        {
            StartDeathSequence();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isDead && other.gameObject.CompareTag("Missile"))
        {
            StartDeathSequence();
        }
    }

    void StartDeathSequence()
    {
        isDead = true;
        Time.timeScale = 0f; // Ekranı dondurmak için

        // --- ALARM VARSA SUSTUR ---
        AudioSource[] allAudioSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource audio in allAudioSources)
        {
            audio.Stop();
        }

        if (explosionAudio != null && explosionAudio.clip != null)
        {
            explosionAudio.ignoreListenerPause = true;
            explosionAudio.Play();
            StartCoroutine(ReloadAfterRealTime(explosionAudio.clip.length));
        }
        else
        {
            StartCoroutine(ReloadAfterRealTime(0.5f));
        }
    }

    IEnumerator ReloadAfterRealTime(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        ReloadCurrentScene();
    }

    void ReloadCurrentScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}