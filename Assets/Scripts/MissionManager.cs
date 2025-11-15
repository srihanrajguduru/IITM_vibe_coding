using System.Collections.Generic;
using UnityEngine;

public class MissionManager : MonoBehaviour
{
    public List<Mission> missions;
    private Mission currentMission;

    void Start()
    {
        // Start the first mission
        if (missions.Count > 0)
        {
            StartMission(missions[0]);
        }
    }

    void Update()
    {
        if (currentMission != null)
        {
            currentMission.UpdateMission();
            if (currentMission.isCompleted)
            {
                // Start the next mission
                int nextMissionIndex = missions.IndexOf(currentMission) + 1;
                if (nextMissionIndex < missions.Count)
                {
                    StartMission(missions[nextMissionIndex]);
                }
                else
                {
                    Debug.Log("All missions completed!");
                }
            }
        }
    }

    void StartMission(Mission mission)
    {
        currentMission = mission;
        currentMission.StartMission();
    }
}
