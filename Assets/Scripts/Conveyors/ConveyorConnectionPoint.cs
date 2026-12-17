using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public enum ConveyorConnectionSide
{
    Front,
    End,
    Left,
    Right,
}

public class ConveyorConnectionPoint : MonoBehaviour
{
    public string pointName;
    Collider connectionTrigger;
    Conveyor conveyor;
    public ConveyorConnectionPoint connectedConveyorPoint;
    [SerializeField] ConveyorConnectionSide connectionSide;
    List<ConveyorConnectionSide> compatibleConnection = new List<ConveyorConnectionSide>();

    private void Start()
    {
        connectionTrigger = GetComponent<Collider>();
        conveyor = GetComponentInParent<Conveyor>();
    }

    public void FindCompatibleConnections(float conveyorAngleDifference)
    {
        Debug.Log(conveyorAngleDifference);
        compatibleConnection.Clear();
        switch (connectionSide)
        {
            case ConveyorConnectionSide.Front:
                if (conveyorAngleDifference == .0f)
                    compatibleConnection.Add(ConveyorConnectionSide.End);
                break;
            case ConveyorConnectionSide.End:
                if (conveyorAngleDifference == .0f)
                    compatibleConnection.Add(ConveyorConnectionSide.Front);
                else if (conveyorAngleDifference == 90.0f)
                    compatibleConnection.Add(ConveyorConnectionSide.Left);
                else if (conveyorAngleDifference == -90.0f)
                    compatibleConnection.Add(ConveyorConnectionSide.Right);
                break;
            case ConveyorConnectionSide.Right:
                if (conveyorAngleDifference == 90.0f)
                    compatibleConnection.Add(ConveyorConnectionSide.End);
                break;
            case ConveyorConnectionSide.Left:
                if (conveyorAngleDifference == -90.0f)
                    compatibleConnection.Add(ConveyorConnectionSide.End);
                break;
        }
    }

    void CheckConnectionPoint(ConveyorConnectionPoint connectionPoint)
    {
        float distance = Vector3.Distance(transform.position, connectionPoint.transform.position);
        if (distance < .05f && connectionPoint != connectedConveyorPoint)
            connectedConveyorPoint = connectionPoint;
        else if (distance > .05f && connectionPoint == connectedConveyorPoint)
            connectedConveyorPoint = null;
    }

    private void OnTriggerEnter(Collider collider)
    {
        Conveyor conveyor = collider.gameObject.GetComponentInParent<Conveyor>();
        if (!conveyor || conveyor == GetComponentInParent<Conveyor>())
            return;
        ConveyorConnectionPoint[] connectionPoints = conveyor.gameObject.GetComponentsInChildren<ConveyorConnectionPoint>();
        foreach(var point in connectionPoints)
            CheckConnectionPoint(point);
    }

    private void OnTriggerExit(Collider collider)
    {
        Conveyor conveyor = collider.gameObject.GetComponentInParent<Conveyor>();
        if (!conveyor)
            return;
        if (connectedConveyorPoint)
        {
            connectedConveyorPoint.connectedConveyorPoint = null;
            connectedConveyorPoint = null;
        }
    }

    public void SetConnectedTransform(ConveyorConnectionPoint connectionPoint) { connectedConveyorPoint = connectionPoint; }
    public List<ConveyorConnectionSide> GetCompatibleConnections() { return compatibleConnection; }
    public ConveyorConnectionSide GetConnectionSide() { return connectionSide; }
    public Conveyor GetConveyor() { return conveyor; }
}

