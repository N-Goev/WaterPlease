using UnityEngine;

public class ZoomingInEvent : IGameEvent
{
    public GameObject ZoomedInObject;

    public ZoomingInEvent(GameObject zoomedInObject) {
        ZoomedInObject = zoomedInObject;
    }
}
