using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private EnemyAnimator enemyAnimator;
    [SerializeField] private EnemyMovement enemyMovement; 
    [SerializeField] private Collider2D currentAttackCollider;
    [SerializeField] private Collider2D attackColliderRight;
    [SerializeField] private Collider2D attackColliderLeft;
    public void AttackAnimationFinished() { EndAttack(); }
    public void CancelAttack() { EndAttack(); }
    private bool isAttacking = false;

    private EnemyStats enemyStats;
    public int Damage => enemyStats != null ? enemyStats.Damage : 1;

    private void Awake()
    {
        if (enemyMovement == null) enemyMovement = GetComponentInParent<EnemyMovement>();
        enemyStats = GetComponentInParent<EnemyStats>();
    }

    void Start()
    {
        currentAttackCollider = attackColliderRight;
        attackColliderRight.enabled = false;
        attackColliderLeft.enabled = false; 
    }

    public void SwitchAttackDirection()
    {
        if (currentAttackCollider == attackColliderRight)
        {
            currentAttackCollider = attackColliderLeft;
        }
        else
        {
            currentAttackCollider = attackColliderRight;
        }
    }

    public bool IsAttackCollider(Collider2D col)
    {
        return col == attackColliderRight || col == attackColliderLeft;
    }

    public void HandleAttack()
    {
        if (isAttacking || enemyMovement.IsStunned || enemyMovement.IsDead) return;
        isAttacking = true;
        enemyMovement.SetBusy(true);
        enemyAnimator.SetIsAttacking();
    }
    private void EndAttack()
    {
        isAttacking = false;
        if (attackColliderRight != null) attackColliderRight.enabled = false;
        if (attackColliderLeft != null) attackColliderLeft.enabled = false;
        enemyMovement.SetBusy(false);
    }

    public void EnableAttackCollider()
    {
        if (isAttacking) currentAttackCollider.enabled = true;
    }

    public void DisableAttackCollider()
    {
        currentAttackCollider.enabled = false;
    }
}
