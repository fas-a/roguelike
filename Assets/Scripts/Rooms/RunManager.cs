using UnityEngine;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }
    [SerializeField] public GameObject currentRoom;
    [SerializeField] public GameObject player;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void LoadRoom(GameObject nextRoom)
    {
        Debug.Log("Loading room: " + nextRoom.name);
        Destroy(currentRoom);
        currentRoom = Instantiate(nextRoom, Vector3.zero, Quaternion.identity);
        player.transform.position = currentRoom.GetComponent<Room>().playerSpawnPoint.position;
    }
}