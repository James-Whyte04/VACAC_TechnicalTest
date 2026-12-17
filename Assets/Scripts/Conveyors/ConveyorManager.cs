using System.Collections.Generic;
using UnityEngine;

public class ConveyorManager : MonoBehaviour
{
    /* currentConveyor refers to the conveyor the pointer is manipulating
     * hoveredConveyor refers to the conveyor the pointer is hovering over */
    Conveyor currentConveyor;
    Conveyor hoveredConveyor;
    PointerController pointerController;

    private void Start()
    {
        pointerController = FindAnyObjectByType<PointerController>();
    }

    /* Method for calculating and snapping the currentConveyor to the closest side of the hovered conveyor */
    public void CalculateClosestConveyorPoint(Vector3 mouseHitPosition)
    {
        float shortestConnectionDist = float.PositiveInfinity;
        float conveyorAngleDifference = Mathf.DeltaAngle(hoveredConveyor.GetConveyorAngle(), currentConveyor.GetConveyorAngle());

        ConveyorConnectionPoint closestCurrentPoint = null;
        ConveyorConnectionPoint closestHoveredPoint = null;

        foreach (var currentPoint in currentConveyor.GetConnectionPoints())
        {
            currentPoint.FindCompatibleConnections(conveyorAngleDifference);

            List<ConveyorConnectionSide> compatibleSides = currentPoint.GetCompatibleConnections();

            if (compatibleSides.Count == 0)
                continue;

            foreach (var hoveredPoint in hoveredConveyor.GetConnectionPoints())
            {
                if (!compatibleSides.Contains(hoveredPoint.GetConnectionSide()))
                    continue;
                /* Check if hovered point is occupied */
                if (hoveredPoint.connectedConveyorPoint)
                    continue;
                /* Check distance from mouse point and hovered point  */
                float distance = Vector3.Distance(mouseHitPosition, hoveredPoint.gameObject.transform.position);

                if (distance < shortestConnectionDist)
                {
                    shortestConnectionDist = distance;
                    closestCurrentPoint = currentPoint;
                    closestHoveredPoint = hoveredPoint;
                }
            }
        }
        if (closestCurrentPoint != null && closestHoveredPoint != null)
        {
            currentConveyor.SnapToPosition(closestCurrentPoint.gameObject.transform.position, closestHoveredPoint.gameObject.transform.position);
        }
    }

    public void PlaceCurrentConveyor()
    {
        currentConveyor.EnterPlacedState();
        pointerController.DeselectConveyor();
    }

    /* Getters */
    public Conveyor GetCurrentConveyor() { return currentConveyor; }
    public Conveyor GetHoveredConveyor() { return hoveredConveyor; }

    /* Setters */
    public void SetCurrentConveyor(Conveyor conveyor) { currentConveyor = conveyor; }
    public void SetHoveredConveyor(Conveyor conveyor) { hoveredConveyor = conveyor; }
}
