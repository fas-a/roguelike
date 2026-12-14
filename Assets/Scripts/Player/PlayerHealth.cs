using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float knockbackDistance = 0.5f;
    [SerializeField] private float stunDuration = 0.1f;

    private PlayerStats playerStats;
    private Coroutine hurtRoutine;

    private bool IsDead => PlayerEvents.Instance != null && PlayerEvents.Instance.IsDead;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsDead) return;

        EnemyAttack enemyAttack = other.GetComponentInParent<EnemyAttack>();
        if (enemyAttack != null && enemyAttack.IsAttackCollider(other))
        {
            Hurt(enemyAttack.transform.position, enemyAttack.Damage);
        }
    }

    public void Hurt(Vector2 sourcePosition, int damage)
    {
        if (IsDead) return;

        playerStats.TakeDamage(damage);
        if (hurtRoutine != null) StopCoroutine(hurtRoutine);
        hurtRoutine = null;

        if (playerStats.IsDead)
        {
            SetStunned(false);
            PlayerEvents.Instance?.RaisePlayerDead();
            return;
        }

        Vector2 dir = (Vector2)transform.position - sourcePosition;
        dir = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.left;

        PlayerEvents.Instance?.RaisePlayerHurt();
        hurtRoutine = StartCoroutine(HurtRoutine(dir));
    }

    private IEnumerator HurtRoutine(Vector2 dir)
    {
        SetStunned(true);
        float speed = knockbackDistance / stunDuration;
        float elapsed = 0f;
        while (elapsed < stunDuration)
        {
            transform.Translate((Vector3)(dir * speed * Time.fixedDeltaTime), Space.World);
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
        SetStunned(false);
        hurtRoutine = null;
    }

    private void SetStunned(bool stunned)
    {
        if (PlayerEvents.Instance != null) PlayerEvents.Instance.IsStunned = stunned;
    }
}
