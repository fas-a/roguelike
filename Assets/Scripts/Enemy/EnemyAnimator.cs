using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private EnemyAttack enemyAttack;
    public void EnableAttackCollider()  { enemyAttack.EnableAttackCollider(); }
    public void DisableAttackCollider() { enemyAttack.DisableAttackCollider(); }

    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip hurtSound;

    private void Awake()
    {
        if (enemyAttack == null) enemyAttack = GetComponentInParent<EnemyAttack>();
    }

    public void SetIsMoving(bool isMoving)
    {
        animator.SetBool("IsWalking", isMoving);
    }

    public void SetIsAttacking()
    {
        animator.SetTrigger("Attack");
    }

    public void SetHurt()
    {
        animator.ResetTrigger("Attack");
        animator.SetTrigger("Hurt");
    }

    public void AttackAnimationFinished() 
    { 
        enemyAttack.AttackAnimationFinished(); 
    }

    public void SetDead()
    {
        animator.SetTrigger("Dead");
    }

    public void PlayAttackSound()
    {
        if (attackSound != null)
            AudioManager.Instance?.PlaySFX(attackSound);
    }
    public void PlayHurtSound()
    {
        if (hurtSound != null)
            AudioManager.Instance?.PlaySFX(hurtSound);
    }
}