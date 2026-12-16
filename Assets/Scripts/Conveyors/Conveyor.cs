using UnityEngine;

public enum ConveyorState
{ 
    Edit,
    Placed
}

[System.Serializable]
public struct ConveyorPoint
{
    public string pointName;
    public Transform pointTransform;
    public Transform connectedTransform;
}

[SelectionBase]
public class Conveyor : MonoBehaviour
{
    [SerializeField] ConveyorPoint startPoint;
    [SerializeField] ConveyorPoint endPoint;
    [SerializeField][Min(0.0f)] float conveyorSpeed;
    PointerController mouseController;
    Collider collider;
    float conveyorAngle;
    bool canConnect = true;
    bool isSnapped;
    ConveyorState conveyorState;

    private void Reset()
    {
        /* Initialise points */
        startPoint.pointName = "Start_Point";
        endPoint.pointName = "End_Point";
        ValidatePoint(ref startPoint);
        ValidatePoint(ref endPoint);
        collider = GetComponentInChildren<Collider>();
    }

    private void OnValidate()
    {
        /* Varify point transforms are valid */
        startPoint.pointName = "Start_Point";
        endPoint.pointName = "End_Point";
        ValidatePoint(ref startPoint);
        ValidatePoint(ref endPoint);
        collider = GetComponentInChildren<Collider>();
    }

    private void Start()
    {
        mouseController = FindAnyObjectByType<PointerController>();
        collider = GetComponentInChildren<Collider>();
    }

    void ValidatePoint(ref ConveyorPoint point)
    {
        if (point.pointTransform != null) return;

        Transform existingPoint = transform.Find(point.pointName);
        if (existingPoint != null) point.pointTransform = existingPoint;
        else
        {
            GameObject newPoint = new GameObject(point.pointName);
            newPoint.transform.SetParent(transform, false);
            point.pointTransform = newPoint.transform;
        }
    }

    public void RotateConveyor()
    {
        conveyorAngle += 90.0f;
        transform.eulerAngles = new Vector3(0.0f, conveyorAngle, 0.0f);
    }

    public void SnapToPosition(Vector3 position, Vector3 offset)
    {
        gameObject.transform.position = position - offset;
        isSnapped = true;
    }

    public void UnsnapFromPosition() { isSnapped = false; }
    public void EnterEditState()
    {
        collider.enabled = false;
        conveyorState = ConveyorState.Edit;
        mouseController.SelectConveyor(this);
    }

    public void EnterPlacedState()
    {
        collider.enabled = true;
        conveyorState = ConveyorState.Placed;
        mouseController.DeselectConveyor();
    }

    /* Getters */
    public ConveyorPoint GetStartPoint() { return startPoint; }
    public ConveyorPoint GetEndPoint() { return endPoint; }
    public float GetConveyorSpeed() {  return conveyorSpeed; }
    public ConveyorState GetConveyorState() { return conveyorState; }
    public bool CanConnect() { return canConnect; }
    public bool IsSnapped() { return isSnapped; }

    /* Setters */
    public void SetConveyorState(ConveyorState state) { conveyorState = state; }
    public void SetConveyorSpeed(float speed) { conveyorSpeed = speed; }
}
