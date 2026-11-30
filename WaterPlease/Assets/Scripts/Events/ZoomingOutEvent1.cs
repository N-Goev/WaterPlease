using UnityEngine;

public class ZoomingOutEvent : IGameEvent
{
    public GameObject ZoomedOutObject;

    public ZoomingOutEvent(GameObject zoomedOutObject)
    {
        ZoomedOutObject = zoomedOutObject;
    }
}
