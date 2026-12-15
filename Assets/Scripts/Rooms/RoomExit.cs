using UnityEngine;

public class RoomExit : MonoBehaviour
{
    private bool isExit = false;
    private bool isLocked = true;
    [SerializeField] private GameObject nextRoom;

    void Start()
    {
        PlayerEvents.Instance.OnPlayerInteract += HandleExit;
    }

    void OnDisable()
    {
        PlayerEvents.Instance.OnPlayerInteract -= HandleExit;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isExit = true;
        }
    }

    public void UnlockExit()
    {
        isLocked = false;
    }

    private void HandleExit()
    {
        if (isExit && !isLocked)
        {
            Debug.Log("Player Interacted with Exit");
            RunManager.Instance?.LoadRoom(nextRoom);
        }
    }
}
