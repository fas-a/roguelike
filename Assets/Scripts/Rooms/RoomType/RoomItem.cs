using UnityEngine;

public class RoomItem : Room
{
    private Items[] items;

    private void Awake()
    {
        items = GetComponentsInChildren<Items>();
    }

    private void OnEnable()
    {
        foreach (Items item in items)
        {
            item.Collected += OnItemPickedUp;
        }
    }

    private void OnDisable()
    {
        foreach (Items item in items)
        {
            item.Collected -= OnItemPickedUp;
        }
    }

    private void OnItemPickedUp(Items item)
    {
        Complete();
    }
}