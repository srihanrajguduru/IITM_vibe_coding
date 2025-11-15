using UnityEngine;

public class EscapeChaseMission : Mission
{
    public float escapeTime = 30f;
    public PoliceManager policeManager;

    private float timer;
    private bool policeChaseStarted = false;

    public override void StartMission()
    {
        missionName = "Escape the Police";
        missionDescription = "Survive the police chase for " + escapeTime + " seconds.";
        isCompleted = false;
        timer = escapeTime;
        StartPoliceChase();
    }

    public override void UpdateMission()
    {
        if (policeChaseStarted)
        {
            timer -= Time.deltaTime;
            if (timer <= 0)
            {
                CompleteMission();
            }
        }
    }

    public override void CompleteMission()
    {
        isCompleted = true;
        EndPoliceChase();
        Debug.Log("Mission Completed: " + missionName);
    }

    void StartPoliceChase()
    {
        if (policeManager != null)
        {
            policeChaseStarted = true;
            policeManager.StartChase();
        }
        else
        {
            Debug.LogError("PoliceManager is not assigned in the EscapeChaseMission script!");
        }
    }

    void EndPoliceChase()
    {
        if (policeManager != null)
        {
            policeChaseStarted = false;
            policeManager.EndChase();
        }
    }
}
