using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public int money = 0;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void AddMoney(int amount)
    {
        money += amount;
    }

    void Die()
    {
        // Handle player death (e.g., respawn, game over)
        Debug.Log("Player has died.");
    }
}
