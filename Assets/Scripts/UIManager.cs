using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Player and Mission References")]
    public PlayerStats playerStats;
    public MissionManager missionManager;

    [Header("UI Elements")]
    public Slider healthSlider;
    public Text moneyText;
    public Text missionText;
    public RawImage minimapImage;

    void Start()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = playerStats.maxHealth;
            healthSlider.value = playerStats.currentHealth;
        }
    }

    void Update()
    {
        if (healthSlider != null)
        {
            healthSlider.value = playerStats.currentHealth;
        }

        if (moneyText != null)
        {
            moneyText.text = "Money: $" + playerStats.money;
        }

        if (missionManager != null && missionManager.currentMission != null)
        {
            missionText.text = missionManager.currentMission.missionName + ": " + missionManager.currentMission.missionDescription;
        }
        else if (missionText != null)
        {
            missionText.text = "No active mission.";
        }
    }
}
