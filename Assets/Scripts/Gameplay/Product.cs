using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class Product : MonoBehaviour
{
    Rigidbody rb;
    Collider collider;
    Conveyor currentConveyor;
    Vector3 currentDestination;


    private void OnTriggerEnter(Collider collider)
    {
        Conveyor conveyor = collider.GetComponentInParent<Conveyor>();
        if (!conveyor)
            return;
        rb.useGravity = false;
        currentConveyor = conveyor;
        currentDestination = conveyor.GetConnectionPoints();
    }
    private void OnTriggerExit(Collider collider)
    {
        
    }
}
