using UnityEngine;

[CreateAssetMenu(fileName = "RoomData", menuName = "Scriptable Objects/RoomData")]
public class RoomData : ScriptableObject
{
    public string roomName;
    public GameObject roomPrefab;
    [Min(0f)] public float weight = 1f;
}
