using UnityEngine;
using TMPro;

public class FlightExamManager : MonoBehaviour
{
    [Header("HUD References")]
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text missionText;

    private bool threatCleared = false;
    private bool missionComplete = false;

    void Start()
    {
        if (statusText != null) statusText.text = "Press G and then hold Space to take off.";
        UpdateMissionHUD("Mission: Take off from the runway.");
    }

    public void EnterDangerZone()
    {
        if (statusText != null)
        {
            statusText.text = "Entered a Dangerous Zone!";
            statusText.color = Color.red;
        }
        UpdateMissionHUD("Mission: Evade the missile and exit the zone!");
    }

    public void ExitDangerZone()
    {
        if (statusText != null)
        {
            statusText.text = "Safe Zone";
            statusText.color = Color.green;
        }
        
        threatCleared = true; 
        UpdateMissionHUD("Mission: Threat evaded. You can now land safely.");
    }

public void CompleteMission()
{
    if (threatCleared)
    {
        missionComplete = true;
        UpdateMissionHUD("Mission Complete: Landing Validated.");
    }
}
    private void UpdateMissionHUD(string message)
    {
        if (missionText != null)
        {
            missionText.text = message;
        }
    }
}