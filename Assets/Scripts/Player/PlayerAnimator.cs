using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private Animator animator;
    private PlayerCombat playerCombat;
    bool isAttacking = false;
    public void DisableAttackCollider() { playerCombat.DisableAttackCollider(); }
    public void EnableAttackCollider()  { playerCombat.EnableAttackCollider(); }

    [SerializeField] private AudioClip attackSound;
    [SerializeField] private AudioClip hurtSound;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        playerCombat = GetComponentInParent<PlayerCombat>();
    }


    private void OnEnable()
    {
        if (PlayerEvents.Instance == null) return;
        PlayerEvents.Instance.OnPlayerMovement += HandlePlayerMovement;
        PlayerEvents.Instance.OnPlayerAttack += HandlePlayerAttack;
        PlayerEvents.Instance.OnPlayerHurt += HandlePlayerHurt;
        PlayerEvents.Instance.OnPlayerDead += HandlePlayerDead;
    }

    private void OnDisable()
    {
        if (PlayerEvents.Instance == null) return;
        PlayerEvents.Instance.OnPlayerMovement -= HandlePlayerMovement;
        PlayerEvents.Instance.OnPlayerAttack -= HandlePlayerAttack;
        PlayerEvents.Instance.OnPlayerHurt -= HandlePlayerHurt;
        PlayerEvents.Instance.OnPlayerDead -= HandlePlayerDead;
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

    private void HandlePlayerDead()
    {
        isAttacking = false;
        animator.ResetTrigger("Attack");
        animator.ResetTrigger("Hurt");
        animator.SetBool("isMoving", false);
        animator.SetTrigger("Dead");
    }

    private void HandlePlayerHurt()
    {
        isAttacking = false;
        animator.ResetTrigger("Attack");
        animator.SetTrigger("Hurt");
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