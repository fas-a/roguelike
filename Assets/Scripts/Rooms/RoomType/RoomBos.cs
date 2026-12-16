
using UnityEngine;

public class BossRoom : Room
{
    private void OnEnable()
    {
        EnemyStats.OnEnemyDied += OnBossDefeated;
    }

    private void OnDisable()
    {
        EnemyStats.OnEnemyDied -= OnBossDefeated;
    }

    private void OnBossDefeated(EnemyStats enemy)
    {
        GameplayUI.Instance?.ShowGameOverMenu();
    }
}
