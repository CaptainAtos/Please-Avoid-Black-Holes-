using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;

    private int currentHealth;
    private PlayerVisuals playerVisuals;

    private void Start()
    {
        currentHealth = maxHealth;
        playerVisuals = GetComponent<PlayerVisuals>();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (playerVisuals != null)
        {
            playerVisuals.ShowDamageSprite();
        }

        Debug.Log("Player HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }
}