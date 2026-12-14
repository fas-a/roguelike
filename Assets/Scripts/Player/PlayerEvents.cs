using UnityEngine;
using System;

public class PlayerEvents : MonoBehaviour
{
    public static PlayerEvents Instance { get; private set; }

    public event Action<bool> OnPlayerMovement;
    public event Action OnPlayerAttack;
    public event Action OnPlayerAttackFinished;
    public event Action OnPlayerHurt;
    public event Action OnPlayerDead;
    public event Action OnPlayerInteract;
    public event Action<int> OnPlayerUseItem;
    public bool IsStunned { get; set; } 
    public bool IsDead { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void RaisePlayerMovement(bool isMoving)
    {
        OnPlayerMovement?.Invoke(isMoving);
    }

    public void RaisePlayerAttackFinished()
    {
        OnPlayerAttackFinished?.Invoke();
    }

    public void RaisePlayerAttack()
    {
        if (IsStunned || IsDead) return;
        OnPlayerAttack?.Invoke();
    }

    public void RaisePlayerUseItem(int slotIndex)
    {
        OnPlayerUseItem?.Invoke(slotIndex);
    }

    public void RaisePlayerInteract()
    {
        OnPlayerInteract?.Invoke();
    }

    public void RaisePlayerDead()
    {
        IsDead = true;
        OnPlayerDead?.Invoke();
    }

    public void RaisePlayerHurt() 
    {
        OnPlayerHurt?.Invoke(); 
    }
}