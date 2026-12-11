using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private PlayerInput playerInput;
    private SpriteRenderer spriteRenderer;
    private bool isMoving;
    private bool isAttacking;

    [SerializeField] private Collider2D attackColliderRight;
    [SerializeField] private Collider2D attackColliderLeft;
    private Collider2D currentAttackCollider;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentAttackCollider = attackColliderRight;
    }

    private void OnEnable()
    {
        if (PlayerEvents.Instance == null) return;
        PlayerEvents.Instance.OnPlayerAttack += HandleAttack;
        PlayerEvents.Instance.OnPlayerAttackFinished += HandleAttackFinished;
    }

    private void OnDisable()
    {
        if (PlayerEvents.Instance == null) return;
        PlayerEvents.Instance.OnPlayerAttack -= HandleAttack;
        PlayerEvents.Instance.OnPlayerAttackFinished -= HandleAttackFinished;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHitBox enemyHitBox = other.GetComponent<EnemyHitBox>();
            if (enemyHitBox != null)
            {
                enemyHitBox.GetHit();
            }
        }
    }

    private void FixedUpdate()
    {
        if (playerInput == null || isAttacking) return;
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
        if (movement.x < 0)
        {
            spriteRenderer.flipX = true;
            currentAttackCollider = attackColliderLeft;
        }
        else if (movement.x > 0)
        {
            spriteRenderer.flipX = false;
            currentAttackCollider = attackColliderRight;
        }
        transform.Translate(movement * speed * Time.fixedDeltaTime);
    }

    private void HandleAttack()
    {
        if (isAttacking) return;
        isAttacking = true;
        currentAttackCollider.enabled = true;
        if (isMoving)
        {
            isMoving = false;
            PlayerEvents.Instance?.RaisePlayerMovement(false);
        }
    }

    private void HandleAttackFinished()
    {
        isAttacking = false;
        currentAttackCollider.enabled = false;
    }
}