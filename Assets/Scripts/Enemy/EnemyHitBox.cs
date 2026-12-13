using UnityEngine;

public class EnemyHitBox : MonoBehaviour
{
    private EnemyMovement enemyMovement;
    private void Awake() { enemyMovement = GetComponentInParent<EnemyMovement>(); }

    public void GetHit(Vector2 sourcePosition)
    {
        if (enemyMovement != null) enemyMovement.Hurt(sourcePosition);
    }
}