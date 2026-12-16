using System.Collections.Generic;
using UnityEngine;

public class ConveyorManager : MonoBehaviour
{
    HashSet<Conveyor> conveyors = new HashSet<Conveyor>();

    private void Start()
    {
        Conveyor[] convs = FindObjectsByType<Conveyor>();
        foreach(var c in convs)
        {
            conveyors.Add(c);
            Debug.Log("ADDED");
        }
    }

    /* Method for snapping the currentConveyor to the closest side of the hovered conveyor */
    public void CalculateClosestConveyorPoint(Vector3 MouseHitPosition, Conveyor currentConveyor, Conveyor hoveredConveyor)
    {
        if (!currentConveyor.CanConnect()) return;

        ConveyorPoint hoveredStartPoint = hoveredConveyor.GetStartPoint();
        ConveyorPoint hoveredEndPoint = hoveredConveyor.GetEndPoint();
        float distToStartPoint = .0f;
        float distToEndPoint = .0f;
        bool canConnectToStart = false;
        bool canConnectToEnd = false;

        /* Check if the hovered conveyor has availible connections and calculate their distance */
        if (!hoveredStartPoint.connectedTransform)
        {
            canConnectToStart = true;
            distToStartPoint =
                Vector3.Distance(MouseHitPosition, hoveredStartPoint.pointTransform.position);
        }
        if (!hoveredEndPoint.connectedTransform)
        {
            canConnectToEnd = true;
            distToEndPoint =
                Vector3.Distance(MouseHitPosition, hoveredEndPoint.pointTransform.position);
        }

        if (canConnectToStart && canConnectToEnd)
        {
            if (distToStartPoint < distToEndPoint)
            {
                /* Connect the currentConveyor end point to the hoveredConveyor start point */
                currentConveyor.SnapToPosition(hoveredStartPoint.pointTransform.position,
                    currentConveyor.GetEndPoint().pointTransform.localPosition);
            }
            else
            {
                /* Connect the currentConveyor start point to the hoveredConveyor end point */
                currentConveyor.SnapToPosition(hoveredEndPoint.pointTransform.position,
                    currentConveyor.GetStartPoint().pointTransform.localPosition);
            }
        }
        else if (canConnectToStart)
        {
            /* Connect the currentConveyor end point to the hoveredConveyor start point */
            currentConveyor.SnapToPosition(hoveredStartPoint.pointTransform.position,
                currentConveyor.GetEndPoint().pointTransform.localPosition);
        }
        else if (canConnectToEnd)
        {
            /* Connect the currentConveyor start point to the hoveredConveyor end point */
            currentConveyor.SnapToPosition(hoveredEndPoint.pointTransform.position,
                currentConveyor.GetStartPoint().pointTransform.localPosition);
        }
    }

    public void ReconfigureConveyorList()
    {

    }
}
