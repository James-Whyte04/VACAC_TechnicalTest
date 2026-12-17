using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class Product : MonoBehaviour
{
    Rigidbody rb;
    Collider collider;
    [SerializeField] Conveyor currentConveyor;
    [SerializeField] Conveyor prevConveyor;
    [SerializeField] Vector3 destinationOffset;
    Vector3 currentDestination;
    Vector3 currentDirection;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        collider = GetComponent<Collider>();
        rb.useGravity = true;
        rb.isKinematic = false;
        collider.isTrigger = true;
        currentConveyor = null;
    }

    private void FixedUpdate()
    {
        if (!rb.isKinematic)
            return;
        /* Checks if the current conveyor has been deleted */
        if (currentConveyor == null)
        {
            DetachFromConveyor(); 
            return;
        }
        CalculateNewPosition();


        if (Vector3.Distance(transform.position, currentDestination) <= 0.1f)
            TransitionToNextConveyor();
    }

    void CalculateNewPosition()
    {
        Vector3 newPos = currentDirection * currentConveyor.GetConveyorSpeed() * Time.fixedDeltaTime;
        rb.MovePosition(transform.position + newPos);
    }

    void DetachFromConveyor()
    {
        UpdateConveyor(null);
        rb.useGravity = true;
        rb.isKinematic = false;
    }

    void AttachToConveyor(Conveyor conveyor)
    {
        rb.useGravity = false;
        rb.isKinematic = true;
        UpdateConveyor(conveyor);
    }

    /* Updates the current and previous conveyor references */
    void UpdateConveyor(Conveyor nextConveyor)
    {
        prevConveyor = currentConveyor;
        currentConveyor = nextConveyor;
        /* Subscibe to event called on entering edit state */
        if (prevConveyor)
            prevConveyor.RemoveProducts.RemoveListener(DetachFromConveyor);
        if (currentConveyor)
            currentConveyor.RemoveProducts.AddListener(DetachFromConveyor);
        CalculateDirectionAndDestination(currentConveyor);
    }

    /* Handles the transition between two conveyor segments */
    void TransitionToNextConveyor()
    {
        if (!currentConveyor)
            return;
        /* Find end point */
        ConveyorConnectionPoint endPoint = null;
        endPoint = currentConveyor.GetEndConnectionPoint();
        if (!endPoint)
        {
            DetachFromConveyor();
            return;
        }
        /* Check if end point has a connection */
        Conveyor nextConveyor = null;
        if (endPoint.connectedConveyorPoint)
        {
            nextConveyor = endPoint.connectedConveyorPoint.GetConveyor();
            if (nextConveyor == null)
                return;
            if (nextConveyor.GetConveyorState() == ConveyorState.Edit)
            {
                DetachFromConveyor();
                return;
            }
            UpdateConveyor(nextConveyor);
        }
        else
        {
            DetachFromConveyor();
        }
    }

    /* Updates the direction and destination of the product to the specified conveyor */
    void CalculateDirectionAndDestination(Conveyor conveyor)
    {
        if (!conveyor)
            return;
        Vector3 destination = conveyor.GetEndConnectionPoint().gameObject.transform.position + destinationOffset;
        Vector3 newDirection = destination - transform.position;
        newDirection.Normalize();
        currentDirection = newDirection;
        transform.rotation = Quaternion.LookRotation(currentDirection);
        /* Add current direction to destination for a bit of give in the destination */
        currentDestination = destination + (currentDirection * .2f);  
    }

    /* Initial attachment to conveyor */
    private void OnTriggerEnter(Collider collider)
    {
        Conveyor conveyor = collider.GetComponentInParent<Conveyor>();
        if (!conveyor || currentConveyor || conveyor == prevConveyor) 
            return;
        /* Attach product to the conveyor */
        if (conveyor.GetConveyorState() == ConveyorState.Placed)
            AttachToConveyor(conveyor);
    }
}


