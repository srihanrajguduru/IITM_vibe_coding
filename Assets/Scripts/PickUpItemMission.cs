using UnityEngine;

public class PickUpItemMission : Mission
{
    public GameObject item;
    private bool itemPickedUp = false;

    public override void StartMission()
    {
        missionName = "Pick Up Item";
        missionDescription = "Pick up the item.";
        isCompleted = false;
        item.SetActive(true);
    }

    public override void UpdateMission()
    {
        if (itemPickedUp)
        {
            CompleteMission();
        }
    }

    public override void CompleteMission()
    {
        isCompleted = true;
        item.SetActive(false);
        Debug.Log("Mission Completed: " + missionName);
    }

    public void SetItemPickedUp()
    {
        itemPickedUp = true;
    }
}
