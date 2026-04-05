using UnityEngine;
using UnityEngine.SceneManagement;

public class PlaneCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Terrain") || collision.gameObject.name.Contains("Terrain"))
        {
            Debug.LogError("Uçak Çakıldı! GAME OVER");
            RestartGame();
        }

        if (collision.gameObject.CompareTag("Missile"))
        {
            Debug.LogError("Füze Çarptı! GAME OVER");
            RestartGame();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // 3. Füze ile İçinden Geçmeli Çarpışma (Eğer Is Trigger açıksa)
        if (other.gameObject.CompareTag("Missile"))
        {
            Debug.LogError("Füze İsabet Etti! GAME OVER");
            RestartGame();
        }
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}