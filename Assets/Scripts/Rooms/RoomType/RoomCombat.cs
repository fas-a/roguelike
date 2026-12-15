
using UnityEngine;

public class CombatRoom : Room
{
    [Header("Combat Configuration")]
    [SerializeField] private WaveSpawner waveSpawner;

    private void OnEnable()
    {
        if (waveSpawner != null)
            waveSpawner.OnCompleted += Complete;
    }

    private void OnDisable()
    {
        if (waveSpawner != null)
            waveSpawner.OnCompleted -= Complete;
    }

    void Awake()
    {
        waveSpawner.StartWaves();
    }
}
