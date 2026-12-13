using UnityEngine;

public class EnemyHitBox : MonoBehaviour
{
    private EnemyMovement enemyMovement;
    private EnemyStats enemyStats;

    private void Awake()
    {
        enemyMovement = GetComponentInParent<EnemyMovement>();
        enemyStats = GetComponentInParent<EnemyStats>();
    }

    public void GetHit(Vector2 sourcePosition, int damage)
    {
        if (enemyStats != null && enemyStats.IsDead) return;
        if (enemyStats != null) enemyStats.TakeDamage(damage);
        if (enemyStats != null && enemyStats.IsDead) return;
        if (enemyMovement != null) enemyMovement.Hurt(sourcePosition);
    }
}