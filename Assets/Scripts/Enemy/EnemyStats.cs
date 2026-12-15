using System;
using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public static event Action<EnemyStats> OnEnemyDied;

    [SerializeField] private EnemyData enemyData;
    private int maxHealth;
    private int currentHealth;
    private int damage;
    private float moveSpeed;

    private void Awake()
    {
        maxHealth = enemyData.maxHealth;
        currentHealth = maxHealth;
        damage = enemyData.damage;
        moveSpeed = enemyData.moveSpeed;
    }

    public int Damage => damage;
    public bool IsDead => currentHealth <= 0;

    public void TakeDamage(int damage)
    {
        if (IsDead) return;
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    private void Die()
    {
        GetComponent<EnemyMovement>().Die();
        GetComponent<EnemyAnimator>().SetDead();
        OnEnemyDied?.Invoke(this);
    }

    public void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    public float GetMoveSpeed => moveSpeed;
}
