using UnityEngine;
using System;

public class PlayerStats : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;
    public int damage = 1;
    public float moveSpeed = 1f;
    public int maxSanity = 100;
    public int currentSanity;

    [Header("Penurunan sanity oleh waktu")]
    [SerializeField, Min(0)] private int sanityDrainAmount = 1;
    [SerializeField, Min(0.1f)] private float sanityDrainInterval = 2f;
    private float drainTimer;

    public bool IsSanityEmpty => currentSanity <= 0;
    public event Action OnStatsChanged;

    public void Awake()
    {
        currentHealth = maxHealth;
        currentSanity = maxSanity;
    }
    private void Start()
    {
        OnStatsChanged?.Invoke();
    }

    private void Update()
    {
        if (IsDead || IsSanityEmpty || sanityDrainAmount <= 0) return;

        drainTimer += Time.deltaTime;
        if (drainTimer < sanityDrainInterval) return;

        while (drainTimer >= sanityDrainInterval && !IsSanityEmpty)
        {
            drainTimer -= sanityDrainInterval;
            currentSanity = Mathf.Max(currentSanity - sanityDrainAmount, 0);
        }
        OnStatsChanged?.Invoke();
    }

    public bool Heal(int amount)
    {
        if (IsDead || amount <= 0) return false;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        OnStatsChanged?.Invoke();
        return true;
    }

    public bool RestoreSanity(int amount)
    {
        if (IsDead || amount <= 0 || currentSanity >= maxSanity) return false;
        currentSanity = Mathf.Min(currentSanity + amount, maxSanity);
        OnStatsChanged?.Invoke();
        return true;
    }

    public bool IsDead => currentHealth <= 0;

    public void TakeDamage(int damage)
    {
        if (IsDead) return;
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;
        OnStatsChanged?.Invoke();
        if(currentHealth <= 0)
        {
            GameplayUI.Instance?.ShowGameOverMenu();
        }
    }
}
