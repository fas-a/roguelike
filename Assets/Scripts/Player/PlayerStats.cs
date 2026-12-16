
using UnityEngine;
using System;

public class PlayerStats : MonoBehaviour
{
    [Header("Player Stats")]
    public int maxHealth = 3;
    public int currentHealth;
    public int damage = 1;
    public float moveSpeed = 1f;

    [Header("Sanity Stats")]
    public int maxSanity = 100;
    public int currentSanity;

    [Header("Sanity Drain")]
    [SerializeField, Min(0)] private int sanityDrainAmount = 1;
    [SerializeField, Min(0.1f)] private float sanityDrainInterval = 2f;
    private float drainTimer;

    [Header("Sanity Vision")]
    [SerializeField] private GameObject vision;
    [SerializeField, Range(0, 100)] private int visionThreshold = 50;

    [Header("Insanity Punishment")]
    [SerializeField, Min(0.1f)] private float insanityDelay = 3f;
    [SerializeField, Min(0.1f)] private float insanityDamageInterval = 2f;
    [SerializeField, Min(1)] private int insanityDamage = 1;

    private float insanityTimer;
    private float insanityDamageTimer;

    public bool IsDead => currentHealth <= 0;
    public bool IsSanityEmpty => currentSanity <= 0;

    public event Action OnStatsChanged;

    private void Awake()
    {
        currentHealth = maxHealth;
        currentSanity = maxSanity;
        if (vision != null)
            vision.SetActive(false);
    }

    private void Start()
    {
        OnStatsChanged?.Invoke();
    }

    private void Update()
    {
        if (IsDead) return;
        HandleSanityDrain();
        HandleSanityPunishment();
    }

    private void HandleSanityDrain()
    {
        if (IsSanityEmpty || sanityDrainAmount <= 0) return;
        drainTimer += Time.deltaTime;
        if (drainTimer < sanityDrainInterval) return;
        while (drainTimer >= sanityDrainInterval && !IsSanityEmpty)
        {
            drainTimer -= sanityDrainInterval;
            currentSanity = Mathf.Max(
                currentSanity - sanityDrainAmount, 0
            );
        }

        OnStatsChanged?.Invoke();
    }

    private void HandleSanityPunishment()
    {
        if (vision != null)
        {
            vision.SetActive(currentSanity <= visionThreshold);
        }
        if (!IsSanityEmpty)
        {
            insanityTimer = 0f;
            insanityDamageTimer = 0f;
            return;
        }
        insanityTimer += Time.deltaTime;
        if (insanityTimer < insanityDelay) return;
        insanityDamageTimer += Time.deltaTime;
        if (insanityDamageTimer >= insanityDamageInterval)
        {
            insanityDamageTimer = 0f;
            TakeDamage(insanityDamage);
            PlayerEvents.Instance?.RaisePlayerHurt();
        }
    }

    public bool Heal(int amount)
    {
        if (IsDead || amount <= 0 || currentHealth >= maxHealth)
            return false;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        OnStatsChanged?.Invoke();
        return true;
    }

    public bool RestoreSanity(int amount)
    {
        if (IsDead || amount <= 0 || currentSanity >= maxSanity)
            return false;

        currentSanity = Mathf.Min(currentSanity + amount, maxSanity);
        OnStatsChanged?.Invoke();
        return true;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) return;
        currentHealth = Mathf.Max(currentHealth - amount, 0);
        if (currentHealth <= 0)
        {
            PlayerEvents.Instance?.RaisePlayerDead();
        }
        OnStatsChanged?.Invoke();
    }

    public void GameOver()
    {
        GameplayUI.Instance?.ShowGameOverMenu();
    }
}
