using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private PlayerInput playerInput;
    private PlayerStats playerStats;
    private PlayerCombat playerCombat;
    private SpriteRenderer spriteRenderer;
    private float speed;
    private bool isMoving;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        playerStats = GetComponent<PlayerStats>();
        playerCombat = GetComponent<PlayerCombat>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        speed = playerStats.moveSpeed;
    }

    private void Start()
    {
        if (PlayerEvents.Instance == null) return;
        PlayerEvents.Instance.OnPlayerAttack += StopMoving;
        PlayerEvents.Instance.OnPlayerHurt += StopMoving;
        PlayerEvents.Instance.OnPlayerDead += StopMoving;
    }

    private void OnDestroy()
    {
        if (PlayerEvents.Instance == null) return;
        PlayerEvents.Instance.OnPlayerAttack -= StopMoving;
        PlayerEvents.Instance.OnPlayerHurt -= StopMoving;
        PlayerEvents.Instance.OnPlayerDead -= StopMoving;
    }

    private bool CanMove()
    {
        if (playerInput == null || playerCombat.IsAttacking) return false;
        PlayerEvents events = PlayerEvents.Instance;
        return events == null || (!events.IsStunned && !events.IsDead);
    }

    private void FixedUpdate()
    {
        if (!CanMove()) return;

        Vector2 movementInput = playerInput.MovementInput;
        bool currentlyMoving = movementInput.sqrMagnitude > 0.01f;
        if (isMoving != currentlyMoving)
        {
            isMoving = currentlyMoving;
            PlayerEvents.Instance?.RaisePlayerMovement(isMoving);
        }

        if (movementInput.x < 0) spriteRenderer.flipX = true;
        else if (movementInput.x > 0) spriteRenderer.flipX = false;

        transform.Translate(new Vector3(movementInput.x, movementInput.y, 0f) * speed * Time.fixedDeltaTime);
    }

    private void StopMoving()
    {
        if (!isMoving) return;
        isMoving = false;
        PlayerEvents.Instance?.RaisePlayerMovement(false);
    }
}
