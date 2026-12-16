using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public const int Capacity = 2;

    private readonly List<ItemData> items = new List<ItemData>(Capacity);
    private PlayerStats playerStats;

    public event Action OnInventoryChanged;

    public IReadOnlyList<ItemData> Items => items;
    public bool IsFull => items.Count >= Capacity;

    [SerializeField] private AudioClip useItemSound;
    [SerializeField] private AudioClip itemPickupSound;

    private void Awake()
    {
        playerStats = GetComponent<PlayerStats>();
    }

    private void Start()
    {
        if (PlayerEvents.Instance == null) return;
        PlayerEvents.Instance.OnPlayerUseItem += UseItem;
    }

    private void OnDestroy()
    {
        if (PlayerEvents.Instance == null) return;
        PlayerEvents.Instance.OnPlayerUseItem -= UseItem;
    }

    public bool TryAdd(ItemData item)
    {
        if (item == null || IsFull) return false;
        items.Add(item);
        if (itemPickupSound != null)
        {
            AudioManager.Instance?.PlaySFX(itemPickupSound);
        }
        OnInventoryChanged?.Invoke();
        return true;
    }

    private void UseItem(int slotIndex)
    {
        PlayerEvents events = PlayerEvents.Instance;
        if (events != null && (events.IsDead || events.IsStunned)) return;
        if (slotIndex < 0 || slotIndex >= items.Count) return;

        ItemData item = items[slotIndex];
        bool healed = playerStats.Heal(item.healthRestore);
        bool calmed = playerStats.RestoreSanity(item.sanityRestore);

        if (!healed && !calmed)
        {
            return;
        }

        items.RemoveAt(slotIndex);
        if (useItemSound != null)
        {
            AudioManager.Instance?.PlaySFX(useItemSound);
        }
        OnInventoryChanged?.Invoke();
    }
}
