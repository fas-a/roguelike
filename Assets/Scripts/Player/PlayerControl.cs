using UnityEngine;
using System.Collections;

public class PlayerControl : MonoBehaviour
{
    private float speed;
    private PlayerInput playerInput;
    private PlayerStats playerStats;
    private SpriteRenderer spriteRenderer;
    private bool isMoving;
    private bool isAttacking = false;

    [SerializeField] private Collider2D attackColliderRight;
    [SerializeField] private Collider2D attackColliderLeft;
    private Collider2D currentAttackCollider;

    [SerializeField] private float knockbackDistance = 0.5f;
    [SerializeField] private float stunDuration = 0.1f;
    private bool isStunned = false;
    private bool isDead = false;
    private Coroutine hurtRoutine;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerStats = GetComponent<PlayerStats>();
        speed = playerStats.moveSpeed;
        currentAttackCollider = attackColliderRight;
        attackColliderRight.enabled = false;
        attackColliderLeft.enabled = false;
    }

    private void Start()
    {
        if (PlayerEvents.Instance == null)
        {
            Debug.LogError("PlayerEvents instance not found!");
            return;
        }

        PlayerEvents.Instance.OnPlayerAttack += HandleAttack;
        PlayerEvents.Instance.OnPlayerAttackFinished += HandleAttackFinished;
    }

    private void OnDestroy()
    {
        if (PlayerEvents.Instance == null) return;

        PlayerEvents.Instance.OnPlayerAttack -= HandleAttack;
        PlayerEvents.Instance.OnPlayerAttackFinished -= HandleAttackFinished;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;
        if (isAttacking && other.CompareTag("Enemy"))
        {
            EnemyHitBox hb = other.GetComponent<EnemyHitBox>();
            if (hb != null)
            {
                hb.GetHit(transform.position, playerStats.damage);
                return;
            }
        }
        EnemyAttack ea = other.GetComponentInParent<EnemyAttack>();
        if (ea != null && ea.IsAttackCollider(other))
        {
            Hurt(ea.transform.position, ea.Damage);
        }
    }

    private void FixedUpdate()
    {
        if (playerInput == null || isAttacking || isStunned || isDead) return;
        Vector2 movementInput = playerInput.MovementInput;
        bool currentlyMoving = movementInput.sqrMagnitude > 0.01f;
        if (isMoving != currentlyMoving)
        {
            isMoving = currentlyMoving;
            PlayerEvents.Instance?.RaisePlayerMovement(isMoving);
        }
        Vector3 movement = new Vector3(
            movementInput.x,
            movementInput.y,
            0f
        );
        if (movement.x < 0 && !spriteRenderer.flipX)
        {
            spriteRenderer.flipX = true;
            currentAttackCollider = attackColliderLeft;
        }
        else if (movement.x > 0 && spriteRenderer.flipX)
        {
            spriteRenderer.flipX = false;
            currentAttackCollider = attackColliderRight;
        }
        transform.Translate(movement * speed * Time.fixedDeltaTime);
    }

    private void HandleAttack()
    {
        if (isAttacking || isStunned || isDead) return;
        isAttacking = true;
        if (isMoving)
        {
            isMoving = false;
            PlayerEvents.Instance?.RaisePlayerMovement(false);
        }
    }

    public void EnableAttackCollider()
    {
        if (isAttacking) currentAttackCollider.enabled = true;
    }

    public void DisableAttackCollider()
    {
        attackColliderRight.enabled = false;
        attackColliderLeft.enabled = false;
    }

    private void HandleAttackFinished()
    {
        isAttacking = false;
        DisableAttackCollider();
    }

    public void Hurt(Vector2 sourcePosition, int damage)
    {
        if (isDead) return;
        playerStats.TakeDamage(damage);
        if (hurtRoutine != null) StopCoroutine(hurtRoutine);
        isAttacking = false;
        if (attackColliderRight != null) attackColliderRight.enabled = false;
        if (attackColliderLeft != null) attackColliderLeft.enabled = false;
        if (isMoving) { isMoving = false; PlayerEvents.Instance?.RaisePlayerMovement(false); }

        if (playerStats.IsDead)
        {
            Die();
            return;
        }

        Vector2 dir = (Vector2)transform.position - sourcePosition;
        dir = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.left;

        PlayerEvents.Instance?.RaisePlayerHurt();
        hurtRoutine = StartCoroutine(HurtRoutine(dir));
    }

    private void Die()
    {
        isDead = true;
        isStunned = false;
        hurtRoutine = null;
        PlayerEvents.Instance?.RaisePlayerDead();
    }

    private IEnumerator HurtRoutine(Vector2 dir)
    {
        isStunned = true;
        if (PlayerEvents.Instance != null) PlayerEvents.Instance.IsStunned = true;
        float spd = knockbackDistance / stunDuration;
        float t = 0f;
        while (t < stunDuration)
        {
            transform.Translate((Vector3)(dir * spd * Time.fixedDeltaTime), Space.World);
            t += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
        isStunned = false;
        if (PlayerEvents.Instance != null) PlayerEvents.Instance.IsStunned = false;
        hurtRoutine = null;
    }
}