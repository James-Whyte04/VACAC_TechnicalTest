using System.Collections.Generic;
using UnityEngine;

public enum ConveyorState
{ 
    Edit,
    Placed
}

[SelectionBase]
public class Conveyor : MonoBehaviour
{
    [SerializeField] List<ConveyorConnectionPoint> conveyorConnectionPoints = new List<ConveyorConnectionPoint>();
    [SerializeField][Min(1.0f)] float conveyorSpeed;
    PointerController mouseController;
    [SerializeField] Collider collider;
    Rigidbody rb;  
    float conveyorAngle;
    bool canRotate = true;
    bool isSnapped;
    ConveyorState conveyorState;

    private void Start()
    {
        mouseController = FindAnyObjectByType<PointerController>();
        rb = GetComponentInChildren<Rigidbody>();
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider c in colliders)
        {
            if (!c.isTrigger)
            {
                collider = c;
                break;
            }
        }
    }

    public void RotateConveyor()
    {
        if (!canRotate) return;
        conveyorAngle += 90.0f;
        if (conveyorAngle >= 360.0f)
            conveyorAngle = .0f;
        transform.eulerAngles = new Vector3(0.0f, conveyorAngle, 0.0f);
        
    }

    public void SnapToPosition(Vector3 currentPosition, Vector3 connectionTransform)
    { 
        Vector3 positionOffset = connectionTransform - currentPosition;
        transform.position += positionOffset;
        isSnapped = true;
        canRotate = false;
    }

    public void UnsnapFromPosition() 
    {
        isSnapped = false;
        canRotate = true;
    }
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
    public List<ConveyorConnectionPoint> GetConnectionPoints() { return conveyorConnectionPoints; }
    public float GetConveyorSpeed() {  return conveyorSpeed; }
    public ConveyorState GetConveyorState() { return conveyorState; }
    public float GetConveyorAngle() { return conveyorAngle; }
    public bool IsSnapped() { return isSnapped; }
   /* public Vector3 GetConveyorDirection() { return (endPoint.pointTransform.position - startPoint.pointTransform.position).normalized; }
    public float GetConveyorLength() { return Vector3.Distance(endPoint.pointTransform.position, startPoint.pointTransform.position); }

    /* Setters */
    public void SetConveyorState(ConveyorState state) { conveyorState = state; }
    public void SetConveyorSpeed(float speed) { conveyorSpeed = speed; }
}
