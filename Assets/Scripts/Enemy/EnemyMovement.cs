using System.Collections;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float knockbackDistance = 0.5f;
    [SerializeField] private float stunDuration = 0.1f;
    [SerializeField] private EnemyAttack enemyAttack;
    [SerializeField] private EnemyAnimator enemyAnimator;
    private SpriteRenderer spriteRenderer;
    private Transform target;
    private bool isBusy;
    private bool isStunned;
    private bool isWalking;
    private Coroutine hurtRoutine;

    private bool isDead;

    public bool IsStunned => isStunned;
    public bool IsDead => isDead;

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        if (hurtRoutine != null) StopCoroutine(hurtRoutine);
        hurtRoutine = null;
        isStunned = false;
        target = null;
        enemyAttack.CancelAttack();
        SetWalking(false);
    }

    private void Awake() 
    { 
        spriteRenderer = GetComponent<SpriteRenderer>(); 
    }

    private void Start()
    {
        moveSpeed = GetComponent<EnemyStats>().GetMoveSpeed;
    }

    public void SetTarget(Transform player) 
    { 
        if (!isDead) target = player; 
    }
    public void StopChasing() 
    { 
        target = null; 
    }
    public void SetBusy(bool busy) 
    { 
        isBusy = busy; 
    }

    public void Hurt(Vector2 sourcePosition)
    {
        if (hurtRoutine != null) StopCoroutine(hurtRoutine);
        enemyAttack.CancelAttack();
        Vector2 dir = (Vector2)transform.position - sourcePosition;
        dir = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
        hurtRoutine = StartCoroutine(HurtRoutine(dir));
    }

    private IEnumerator HurtRoutine(Vector2 dir)
    {
        isStunned = true;
        SetWalking(false);
        enemyAnimator.SetHurt();
        float speed = knockbackDistance / stunDuration;
        float t = 0f;
        while (t < stunDuration)
        {
            transform.position += (Vector3)(dir * speed * Time.deltaTime);
            t += Time.deltaTime;
            yield return null;
        }
        isStunned = false;
        hurtRoutine = null;
    }

    private void SetWalking(bool walking)
    {
        if (isWalking == walking) return;
        isWalking = walking;
        enemyAnimator.SetIsMoving(walking);
    }

    private void Update()
    {
        if (isDead) return;
        bool shouldMove = target != null && !isBusy && !isStunned;
        SetWalking(shouldMove);
        if (!shouldMove) return;

        Vector2 direction = (target.position - transform.position).normalized;

        if (direction.x < 0 && !spriteRenderer.flipX)
        {
            spriteRenderer.flipX = true;
            enemyAttack.SwitchAttackDirection();
        }
        else if (direction.x > 0 && spriteRenderer.flipX)
        {
            spriteRenderer.flipX = false;
            enemyAttack.SwitchAttackDirection();
        }

        transform.position += (Vector3)(direction * moveSpeed * Time.deltaTime);
    }
}
