using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public PickUpItemMission mission;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (mission != null)
            {
                mission.SetItemPickedUp();
                gameObject.SetActive(false);
            }
            else
            {
                Debug.LogError("Mission is not assigned in the ItemPickup script!");
            }
        }
    }
}
