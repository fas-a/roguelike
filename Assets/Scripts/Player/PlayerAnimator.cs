using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private Animator animator;
    bool isAttacking = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        if (PlayerEvents.Instance == null) return;
        PlayerEvents.Instance.OnPlayerMovement += HandlePlayerMovement;
        PlayerEvents.Instance.OnPlayerAttack += HandlePlayerAttack;
    }

    private void OnDisable()
    {
        if (PlayerEvents.Instance == null) return;
        PlayerEvents.Instance.OnPlayerMovement -= HandlePlayerMovement;
        PlayerEvents.Instance.OnPlayerAttack -= HandlePlayerAttack;
    }

    private void HandlePlayerMovement(bool isMoving)
    {
        animator.SetBool("isMoving", isMoving);
    }

    private void HandlePlayerAttack()
    {
        if (isAttacking) return;
        isAttacking = true;
        animator.SetTrigger("Attack");
    }

    public void AttackAnimationFinished()
    {
        isAttacking = false;
        PlayerEvents.Instance?.RaisePlayerAttackFinished();
    }
}