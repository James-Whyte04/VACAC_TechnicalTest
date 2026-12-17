using System.Collections.Generic;
using System.Net;
using UnityEngine;
using UnityEngine.Events;

public enum ConveyorState
{ 
    Edit,
    Placed
}

/* Base class for individual conveyors */
[SelectionBase]
public class Conveyor : MonoBehaviour
{
    [SerializeField] List<ConveyorConnectionPoint> conveyorConnectionPoints = new List<ConveyorConnectionPoint>();
    [SerializeField][Min(1.0f)] float conveyorSpeed;
    [SerializeField] Collider collider;
    PointerController pointerController;
    [SerializeField] ConveyorState conveyorState = ConveyorState.Placed;
    Rigidbody rb;
    float conveyorAngle;
    bool canRotate = true;
    bool isSnapped;

    public UnityEvent RemoveProducts;

    private void Start()
    {
        pointerController = FindAnyObjectByType<PointerController>();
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
        /* Set default angle */
        conveyorAngle = 0.0f;
        transform.eulerAngles = new Vector3(0.0f, conveyorAngle, 0.0f);
    }

    private void OnDestroy()
    {
        RemoveProducts.Invoke();
        RemoveProducts.RemoveAllListeners();
    }

    public void RotateConveyor()
    {
        if (!canRotate) return;
        conveyorAngle += 90.0f;
        if (conveyorAngle >= 360.0f)
            conveyorAngle = .0f;
        transform.eulerAngles = new Vector3(0.0f, conveyorAngle, 0.0f);
        
    }

    /* For snapping the conveyor to a desired location */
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
        conveyorState = ConveyorState.Edit;
        collider.enabled = false;
        RemoveProducts.Invoke();
    }

    public void EnterPlacedState()
    {
        conveyorState = ConveyorState.Placed;
        collider.enabled = true;
    }

    /* Getters */
    public List<ConveyorConnectionPoint> GetConnectionPoints() { return conveyorConnectionPoints; }
    public float GetConveyorSpeed() {  return conveyorSpeed; }
    public float GetConveyorAngle() { return conveyorAngle; }
    public ConveyorConnectionPoint GetEndConnectionPoint()
    {
        foreach (var point in conveyorConnectionPoints)
        {
            if (point.GetConnectionSide() == ConveyorConnectionSide.End)
            {
                return point;
            }
        }
        Debug.Log($"{name} Does not contain an end connection point");
        return null;
    }
    public bool IsSnapped() { return isSnapped; }
    public ConveyorState GetConveyorState() { return conveyorState; }

    /* Setters */
    public void SetConveyorSpeed(float speed) { conveyorSpeed = speed; }
}
