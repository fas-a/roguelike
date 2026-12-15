
using System.Collections.Generic;
using UnityEngine;

public class CombatRoom : Room
{
    [Header("Wave Configuration")]
    [SerializeField] private WaveConfig[] waves;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnOffset = 0.5f;

    private HashSet<EnemyStats> aliveEnemies = new();

    private int currentWaveIndex;

    private bool isCompleted;
    private bool isActivated;

    private void OnEnable()
    {
        EnemyStats.OnEnemyDied += OnEnemyDefeated;
    }

    private void OnDisable()
    {
        EnemyStats.OnEnemyDied -= OnEnemyDefeated;
    }

    private void Awake()
    {
        Activate();
    }

    public override void Activate()
    {
        if (isActivated || isCompleted) return;

        base.Activate();
        isActivated = true;

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("CombatRoom has no spawn points!");
            Complete();
            return;
        }

        if (waves == null || waves.Length == 0)
        {
            Debug.LogWarning("CombatRoom has no waves!");
            Complete();
            return;
        }

        StartNextWave();
    }

    private void StartNextWave()
    {
        if (currentWaveIndex >= waves.Length)
        {
            Complete();
            return;
        }

        WaveConfig wave = waves[currentWaveIndex];

        Debug.Log($"Starting Wave {currentWaveIndex + 1}");

        currentWaveIndex++;

        SpawnEnemies(wave);
        
        if (aliveEnemies.Count == 0)
        {
            StartNextWave();
        }
    }


    private void SpawnEnemies(WaveConfig wave)
    {
        int spawnPointIndex = 0;
    
        foreach (EnemyConfig config in wave.enemies)
        {
            if (config.enemyPrefab == null) continue;
    
            for (int i = 0; i < config.spawnCount; i++)
            {
                Transform spawnPoint = spawnPoints[spawnPointIndex];
    
                Vector2 offset = Random.insideUnitCircle * spawnOffset;
    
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
                    Debug.LogError(
                        $"{config.enemyPrefab.name} is missing EnemyStats!"
                    );
    
                    Destroy(enemyObject);
                }
    
                spawnPointIndex = (spawnPointIndex + 1) % spawnPoints.Length;
            }
        }
    }

    private Transform GetRandomSpawnPoint()
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);

        return spawnPoints[randomIndex];
    }

    private void OnEnemyDefeated(EnemyStats enemy)
    {
        if (!aliveEnemies.Remove(enemy)) return;

        Debug.Log($"Remaining Enemies: {aliveEnemies.Count}");

        if (aliveEnemies.Count == 0)
        {
            Debug.Log($"Wave {currentWaveIndex} Completed!");

            StartNextWave();
        }
    }

    public override void Complete()
    {
        if (isCompleted) return;

        isCompleted = true;

        Debug.Log("Combat Room Completed");

        UnlockExits();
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