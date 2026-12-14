using System.Collections.Generic;
using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    private PlayerInventory inventory;
    private readonly List<Items> nearbyItems = new List<Items>();

    private void Awake()
    {
        inventory = GetComponent<PlayerInventory>();
    }

    private void Start()
    {
        if (PlayerEvents.Instance == null) return;
        PlayerEvents.Instance.OnPlayerInteract += HandleInteract;
    }

    private void OnDestroy()
    {
        if (PlayerEvents.Instance == null) return;
        PlayerEvents.Instance.OnPlayerInteract -= HandleInteract;
    }

    public void Register(Items item)
    {
        if (!nearbyItems.Contains(item)) nearbyItems.Add(item);
    }

    public void Unregister(Items item)
    {
        nearbyItems.Remove(item);
    }

    private void HandleInteract()
    {
        if (PlayerEvents.Instance != null && (PlayerEvents.Instance.IsDead || PlayerEvents.Instance.IsStunned)) return;

        Items nearest = GetNearestItem();
        if (nearest == null) return;

        if (!inventory.TryAdd(nearest.Data))
        {
            Debug.Log("Inventory penuh (maks " + PlayerInventory.Capacity + " item).");
            return;
        }

        nearbyItems.Remove(nearest);
        nearest.Collect();
    }

    private Items GetNearestItem()
    {
        Items nearest = null;
        float bestDist = float.MaxValue;
        for (int i = nearbyItems.Count - 1; i >= 0; i--)
        {
            if (nearbyItems[i] == null) { nearbyItems.RemoveAt(i); continue; }
            float d = ((Vector2)nearbyItems[i].transform.position - (Vector2)transform.position).sqrMagnitude;
            if (d < bestDist) { bestDist = d; nearest = nearbyItems[i]; }
        }
        return nearest;
    }
}
