using UnityEngine;

public class RoomStarting : Room
{
    void Start()
    {
        Complete();
    }

    public override void Activate()
    {
        base.Activate();
    }

    public override void Complete()
    {
        UnlockExits();
    }
}
