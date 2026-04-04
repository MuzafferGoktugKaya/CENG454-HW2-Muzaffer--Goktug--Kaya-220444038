using UnityEngine;

public class LandingGearController : MonoBehaviour
{
    [SerializeField] private GameObject gearVisuals;
    [SerializeField] private float warningDistance = 5f;
    
    private bool isGearDeployed = true; // Başlangıç durumu: Tekerlekler açık

    void Update()
    {
        // G tuşu kontrolü
        if (Input.GetKeyDown(KeyCode.G))
        {
            isGearDeployed = !isGearDeployed;
            if(gearVisuals != null) gearVisuals.SetActive(isGearDeployed);
            Debug.Log("Gear Deployed: " + isGearDeployed);
        }

        // Raycast ve Mesafe Kontrolü
        RaycastHit hit;
        Vector3 down = transform.TransformDirection(Vector3.down);

        if (Physics.Raycast(transform.position, down, out hit, warningDistance))
        {
            // Eğer mesafe 5m'den azsa ve tekerlekler kapalıysa uyarı ver
            if (!isGearDeployed)
            {
                Debug.LogWarning("WARNING: DEPLOY GEAR"); // Konsolda başarıyla gördüğün uyarı
            }
        }
        
        // Şimdilik kullanacağımız debug ray görselleştirmesi
        Debug.DrawRay(transform.position, down * warningDistance, Color.red);
    }
}