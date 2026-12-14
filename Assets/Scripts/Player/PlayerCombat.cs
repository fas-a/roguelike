using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [SerializeField] private Collider2D attackColliderRight;
    [SerializeField] private Collider2D attackColliderLeft;

    private PlayerStats playerStats;
    private SpriteRenderer spriteRenderer;
    private bool isAttacking;
    public bool IsAttacking => isAttacking;
    private Collider2D CurrentAttackCollider => spriteRenderer.flipX ? attackColliderLeft : attackColliderRight;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        DisableAttackCollider();
    }

    private void Start()
    {
        if (PlayerEvents.Instance == null)
        {
            Debug.LogError("PlayerEvents instance not found!");
            return;
        }

        PlayerEvents.Instance.OnPlayerAttack += HandleAttack;
        PlayerEvents.Instance.OnPlayerAttackFinished += CancelAttack;
        PlayerEvents.Instance.OnPlayerHurt += CancelAttack;
        PlayerEvents.Instance.OnPlayerDead += CancelAttack;
    }

    private void OnDestroy()
    {
        if (PlayerEvents.Instance == null) return;
        PlayerEvents.Instance.OnPlayerAttack -= HandleAttack;
        PlayerEvents.Instance.OnPlayerAttackFinished -= CancelAttack;
        PlayerEvents.Instance.OnPlayerHurt -= CancelAttack;
        PlayerEvents.Instance.OnPlayerDead -= CancelAttack;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isAttacking || !other.CompareTag("Enemy")) return;

        EnemyHitBox hitBox = other.GetComponent<EnemyHitBox>();
        if (hitBox != null) hitBox.GetHit(transform.position, playerStats.damage);
    }

    private void HandleAttack()
    {
        if (isAttacking) return;
        PlayerEvents events = PlayerEvents.Instance;
        if (events != null && (events.IsStunned || events.IsDead)) return;
        isAttacking = true;
    }

    public void EnableAttackCollider()
    {
        if (isAttacking) CurrentAttackCollider.enabled = true;
    }

    public void DisableAttackCollider()
    {
        if (attackColliderRight != null) attackColliderRight.enabled = false;
        if (attackColliderLeft != null) attackColliderLeft.enabled = false;
    }

    private void CancelAttack()
    {
        isAttacking = false;
        DisableAttackCollider();
    }
}
