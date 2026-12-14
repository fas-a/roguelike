using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite icon;

    [Header("Efek saat dipakai")]
    [Min(0)] public int healthRestore = 0;
    [Min(0)] public int sanityRestore = 0;
}
