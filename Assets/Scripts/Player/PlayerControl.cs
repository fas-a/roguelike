using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private PlayerInput playerInput;
    private SpriteRenderer spriteRenderer;
    private bool isMoving;
    private bool isAttacking;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        spriteRenderer = GetComponent<SpriteRenderer>();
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
        }
        else if (movement.x > 0)
        {
            spriteRenderer.flipX = false;
        }
        transform.Translate(movement * speed * Time.fixedDeltaTime);
    }

    private void HandleAttack()
    {
        if (isAttacking) return;
        isAttacking = true;
        if (isMoving)
        {
            isMoving = false;
            PlayerEvents.Instance?.RaisePlayerMovement(false);
        }
    }

    private void HandleAttackFinished()
    {
        isAttacking = false;
    }
}