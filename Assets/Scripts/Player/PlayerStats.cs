using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;
    public int damage = 1;
    public float moveSpeed = 1f;

    public void Awake()
    {
        currentHealth = maxHealth;
    }

    public bool IsDead => currentHealth <= 0;

    public void TakeDamage(int damage)
    {
        if (IsDead) return;
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;
        Debug.Log($"Player took {damage} damage. Current health: {currentHealth}");
    }
}
