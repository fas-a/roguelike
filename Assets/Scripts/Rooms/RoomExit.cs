using UnityEngine;

public class RoomExit : MonoBehaviour
{
    private bool isExit = false;
    private bool isLocked = true;

    [SerializeField] private GameObject nextRoom;

    private void Start()
    {
        PlayerEvents.Instance.OnPlayerInteract += HandleExit;
    }

    private void OnDisable()
    {
        if (PlayerEvents.Instance != null)
        {
            PlayerEvents.Instance.OnPlayerInteract -= HandleExit;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isExit = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isExit = false;
        }
    }

    public void UnlockExit()
    {
        isLocked = false;
    }

    public void SetNextRoom(GameObject room)
    {
        nextRoom = room;
    }

    private void HandleExit()
    {
        if (isExit && !isLocked && nextRoom != null)
        {
            RunManager.Instance?.LoadRoom(nextRoom);
        }
    }
}