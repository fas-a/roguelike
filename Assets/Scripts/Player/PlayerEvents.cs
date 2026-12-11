using UnityEngine;
using System;

public class PlayerEvents : MonoBehaviour
{
    public static PlayerEvents Instance { get; private set; }

    public event Action<bool> OnPlayerMovement;
    public event Action OnPlayerAttack;
    public event Action OnPlayerAttackFinished;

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

    public void RaisePlayerAttack()
    {
        OnPlayerAttack?.Invoke();
    }

    public void RaisePlayerAttackFinished()
    {
        OnPlayerAttackFinished?.Invoke();
    }
}