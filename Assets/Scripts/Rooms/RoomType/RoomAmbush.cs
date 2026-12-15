
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ItemPool
{
    public GameObject item;
    public float weight;
}
public class RoomAmbush : Room
{
    [Header("Ambush Configuration")]
    [SerializeField] private GameObject bait;
    [SerializeField] private List<ItemPool> itemsPool;
    [SerializeField] private WaveSpawner waveSpawner;
    private bool isAmbushTriggered;
    private void OnEnable()
    {
        if (waveSpawner != null)
            waveSpawner.OnCompleted += Complete;
        GachaItem();
        if (bait != null)
            bait.GetComponentInChildren<Items>().Collected += TriggerAmbush;
    }

    private void OnDisable()
    {
        if (waveSpawner != null)
            waveSpawner.OnCompleted -= Complete;
        if (bait != null)
            bait.GetComponentInChildren<Items>().Collected -= TriggerAmbush;
    }

    public void TriggerAmbush(Items collectedItem)
    {
        if (isAmbushTriggered)
            return;
        isAmbushTriggered = true;
        waveSpawner.StartWaves();
    }

    private void GachaItem()
    {
        if (itemsPool == null || itemsPool.Count == 0)
            return;

        float totalWeight = 0f;
        foreach (var item in itemsPool)
        {
            totalWeight += item.weight;
        }

        float randomValue = Random.Range(0f, totalWeight);
        float cumulativeWeight = 0f;

        foreach (var item in itemsPool)
        {
            cumulativeWeight += item.weight;
            if (randomValue <= cumulativeWeight)
            {
                GameObject obj = Instantiate(item.item, transform.position, Quaternion.identity);
                obj.transform.SetParent(bait.transform);
                break;
            }
        }
    }
}
