using UnityEngine;

public class LandingGearController : MonoBehaviour
{
    [SerializeField] private GameObject gearVisuals;
    [SerializeField] private float warningDistance = 5f;
    
    public bool isGearDeployed = true; 

    void Update()
    {
        // G tuşu kontrolü
        if (Input.GetKeyDown(KeyCode.G))
        {
            isGearDeployed = !isGearDeployed;
            if(gearVisuals != null) gearVisuals.SetActive(isGearDeployed);
            Debug.Log("Gear Deployed: " + isGearDeployed);
        }

        RaycastHit hit;
        Vector3 down = transform.TransformDirection(Vector3.down);

        if (Physics.Raycast(transform.position, down, out hit, warningDistance))
        {
            if (!isGearDeployed)
            {
                Debug.LogWarning("WARNING: DEPLOY GEAR");
            }
        }
        
        Debug.DrawRay(transform.position, down * warningDistance, Color.red);
    }
}