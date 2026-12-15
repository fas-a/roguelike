using UnityEngine;

public class ItemChoiceGroup : MonoBehaviour
{
    [SerializeField] private Items[] choices;

    private bool resolved;

    private void Start()
    {
        foreach (Items item in choices)
        {
            if (item != null) item.Collected += OnItemCollected;
        }
    }

    private void OnDestroy()
    {
        foreach (Items item in choices)
        {
            if (item != null) item.Collected -= OnItemCollected;
        }
    }

    private void OnItemCollected(Items taken)
    {
        if (resolved) return;
        resolved = true;

        foreach (Items item in choices)
        {
            if (item != null && item != taken) item.Dismiss();
        }
    }
}
