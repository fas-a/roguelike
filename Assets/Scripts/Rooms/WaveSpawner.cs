
using System;
using System.Collections.Generic;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [Header("Wave Configuration")]
    [SerializeField] private WaveConfig[] waves;
    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnOffset = 0.5f;
    private HashSet<EnemyStats> aliveEnemies = new();
    private int currentWaveIndex;
    private bool isStarted;
    private bool isCompleted;
    public event Action OnCompleted;

    private void OnEnable()
    {
        EnemyStats.OnEnemyDied += OnEnemyDefeated;
    }

    private void OnDisable()
    {
        EnemyStats.OnEnemyDied -= OnEnemyDefeated;
    }

    public void StartWaves()
    {
        if (isStarted || isCompleted) return;
        isStarted = true;
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            CompleteWaves();
            return;
        }
        if (waves == null || waves.Length == 0)
        {
            CompleteWaves();
            return;
        }
        StartNextWave();
    }

    private void StartNextWave()
    {
        while (currentWaveIndex < waves.Length)
        {
            WaveConfig wave = waves[currentWaveIndex];
            currentWaveIndex++;
            SpawnEnemies(wave);
            if (aliveEnemies.Count > 0)
                return;
        }
        CompleteWaves();
    }

    private void SpawnEnemies(WaveConfig wave)
    {
        int spawnPointIndex = 0;
        if (wave.enemies == null) return;
        foreach (EnemyConfig config in wave.enemies)
        {
            if (config.enemyPrefab == null) continue;
            for (int i = 0; i < config.spawnCount; i++)
            {
                Transform spawnPoint = spawnPoints[spawnPointIndex];
                Vector2 offset = UnityEngine.Random.insideUnitCircle * spawnOffset;
                Vector3 spawnPosition = spawnPoint.position + (Vector3)offset;
                GameObject enemyObject = Instantiate(
                    config.enemyPrefab,
                    spawnPosition,
                    Quaternion.identity,
                    transform
                );
                EnemyStats enemy = enemyObject.GetComponent<EnemyStats>();
                if (enemy != null)
                {
                    aliveEnemies.Add(enemy);
                }
                else
                {
                    Destroy(enemyObject);
                }
                spawnPointIndex = (spawnPointIndex + 1) % spawnPoints.Length;
            }
        }
    }

    private void OnEnemyDefeated(EnemyStats enemy)
    {
        if (!aliveEnemies.Remove(enemy)) return;
        if (aliveEnemies.Count == 0)
        {
            StartNextWave();
        }
    }

    private void CompleteWaves()
    {
        if (isCompleted) return;
        isCompleted = true;
        OnCompleted?.Invoke();
    }
}

[System.Serializable]
public class WaveConfig
{
    public EnemyConfig[] enemies;
}

[System.Serializable]
public class EnemyConfig
{
    public GameObject enemyPrefab;
    public int spawnCount = 1;
}
