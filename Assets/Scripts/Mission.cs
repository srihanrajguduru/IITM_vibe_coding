using UnityEngine;

public abstract class Mission : MonoBehaviour
{
    public string missionName;
    public string missionDescription;
    public bool isCompleted = false;

    public abstract void StartMission();
    public abstract void UpdateMission();
    public abstract void CompleteMission();
}
