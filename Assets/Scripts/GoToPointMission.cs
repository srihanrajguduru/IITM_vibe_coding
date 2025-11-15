using UnityEngine;

public class GoToPointMission : Mission
{
    public Transform target;
    public float targetRadius = 3f;
    private GameObject marker;

    public override void StartMission()
    {
        missionName = "Go to Point";
        missionDescription = "Go to the marked location.";
        isCompleted = false;

        // Create a marker at the target location
        marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.transform.position = target.position;
        marker.GetComponent<Renderer>().material.color = Color.yellow;
        marker.GetComponent<Collider>().isTrigger = true;
    }

    public override void UpdateMission()
    {
        if (Vector3.Distance(transform.position, target.position) < targetRadius)
        {
            CompleteMission();
        }
    }

    public override void CompleteMission()
    {
        isCompleted = true;
        Destroy(marker);
        Debug.Log("Mission Completed: " + missionName);
    }
}
