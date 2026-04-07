using UnityEngine;
using UnityEngine.SceneManagement;

public class LandingAreaController : MonoBehaviour
{
    [SerializeField] private FlightExamManager examManager;
    [SerializeField] private AudioSource victoryAudio; 
    private bool isFinished = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isFinished)
        {
            isFinished = true;
            Debug.Log("Güvenli iniş yapıldı!");

            if (examManager != null) examManager.CompleteMission();

            if (victoryAudio != null && victoryAudio.clip != null)
            {
                victoryAudio.Play();
                Invoke("RestartScene", victoryAudio.clip.length);
            }
            else
            {
                ReloadCurrentScene();
            }
        }
    }
    void ReloadCurrentScene()
    {
        Time.timeScale = 2f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}