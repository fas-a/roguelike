using UnityEngine;

public class EnemyAttackZone : MonoBehaviour
{
    [SerializeField] private EnemyAttack enemyAttack;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            enemyAttack.HandleAttack();
    }
}