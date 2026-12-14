using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public const int Capacity = 2;

    private readonly List<ItemData> items = new List<ItemData>(Capacity);

    public event Action OnInventoryChanged;

    public IReadOnlyList<ItemData> Items => items;
    public bool IsFull => items.Count >= Capacity;

    public bool TryAdd(ItemData item)
    {
        if (item == null || IsFull) return false;
        items.Add(item);
        Debug.Log($"Picked up {item.itemName}. Inventory: {items.Count}/{Capacity}");
        OnInventoryChanged?.Invoke();
        return true;
    }
}
