using UnityEngine;
using System.Collections.Generic;

public abstract class Room : MonoBehaviour
{
    [SerializeField] private RoomExit[] door;
    public Transform playerSpawnPoint;
    public GameObject doorOpen;
    public GameObject doorClosed;

    public void Complete()
    {
        UnlockExits();
    }

    protected void UnlockExits()
    {
        doorClosed.SetActive(false);
        doorOpen.SetActive(true);
        foreach (RoomExit exit in door)
        {
            exit.UnlockExit();
        }
    }
}
