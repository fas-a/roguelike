using UnityEngine;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    [Header("Room Configuration")]
    [SerializeField] private RoomData[] roomPool;
    [SerializeField] private GameObject bossRoom;
    [SerializeField] private int maxNormalRooms = 5;

    [Header("References")]
    [SerializeField] private GameObject currentRoom;
    [SerializeField] private GameObject player;

    [SerializeField] private AudioClip bgmMusic;
    private int currentRoomCount;
    private bool isBossRoom;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        AudioManager.Instance?.PlayMusic(bgmMusic);
        SetupNextRoom(currentRoom.GetComponent<Room>());
    }

    public void LoadRoom(GameObject nextRoom)
    {
        if (nextRoom == null) return;
        if (currentRoom != null)
        {
            Destroy(currentRoom);
        }
        currentRoom = Instantiate(
            nextRoom,
            Vector3.zero,
            Quaternion.identity
        );

        Room room = currentRoom.GetComponent<Room>();

        if (!isBossRoom)
        {
            currentRoomCount++;
        }

        player.transform.position = room.playerSpawnPoint.position;

        SetupNextRoom(room);
    }

    private void SetupNextRoom(Room room)
    {
        if (currentRoomCount >= maxNormalRooms)
        {
            isBossRoom = true;
            room.SetNextRoom(null);
            return;
        }

        GameObject nextRoom = GetRandomRoom();

        room.SetNextRoom(nextRoom);
    }

    private GameObject GetRandomRoom()
    {
        float totalWeight = 0f;

        foreach (RoomData data in roomPool)
        {
            if (data != null && data.roomPrefab != null)
            {
                totalWeight += data.weight;
            }
        }

        if (totalWeight <= 0f)
        {
            return null;
        }

        float randomValue = Random.Range(0f, totalWeight);

        foreach (RoomData data in roomPool)
        {
            if (data == null || data.roomPrefab == null || data.weight <= 0f)
                continue;

            randomValue -= data.weight;

            if (randomValue <= 0f)
            {
                return data.roomPrefab;
            }
        }

        return null;
    }
}