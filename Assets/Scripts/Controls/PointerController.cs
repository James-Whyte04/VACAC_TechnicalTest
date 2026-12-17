using UnityEngine;
using UnityEngine.InputSystem;

public class PointerController : MonoBehaviour
{
    ConveyorManager conveyorManager;
    float placementHeight;
    
    [SerializeField] GameObject conveyorPrefab;
    [SerializeField] Transform zeroTransform;
    private void Start()
    {
        conveyorManager = FindAnyObjectByType<ConveyorManager>();
        
        ///* PLACEHOLDER CODE FOR TESTING */
        //GameObject obj = Instantiate(conveyorPrefab, zeroTransform.position, Quaternion.identity);
        //SelectConveyor(obj.GetComponent<Conveyor>());
        ///* END OF PLACEHOLDER CODE */
    }

    private void LateUpdate()
    {
        Ray pointerRay = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane horizontalPlane = new Plane(Vector3.up, new Vector3(0.0f, placementHeight, 0.0f));

        /* Physics Raycast to check if pointer is hovering over a conveyor */
        if (Physics.Raycast(pointerRay, out RaycastHit hit, 1000.0f))
        {
            Conveyor conveyor = hit.collider.gameObject.GetComponentInParent<Conveyor>();
            if (conveyor)
            {
                conveyorManager.SetHoveredConveyor(conveyor);
                if (conveyorManager.GetCurrentConveyor() && conveyorManager.GetHoveredConveyor())
                    conveyorManager.CalculateClosestConveyorPoint(hit.point);
            }
            else if (conveyorManager.GetCurrentConveyor() != null && conveyorManager.GetCurrentConveyor().IsSnapped())
            {
                conveyorManager.SetHoveredConveyor(null);
                conveyorManager.GetCurrentConveyor().UnsnapFromPosition();
            }
        }
        else
        {
            conveyorManager.SetHoveredConveyor(null);
            if (conveyorManager.GetCurrentConveyor() != null && conveyorManager.GetCurrentConveyor().IsSnapped())
            {
                conveyorManager.GetCurrentConveyor().UnsnapFromPosition();
            }
        }

        /* Plane Raycast provides a fixed height for the currentConveyor */
        if (conveyorManager.GetCurrentConveyor() != null && !conveyorManager.GetCurrentConveyor().IsSnapped())
        {
            if (horizontalPlane.Raycast(pointerRay, out float pos))
            {
                Vector3 worldPosition = pointerRay.GetPoint(pos);
                conveyorManager.GetCurrentConveyor().gameObject.transform.position = worldPosition;
            }
        }
    }

    public void SelectConveyor(Conveyor conveyor)
    {
        conveyorManager.SetCurrentConveyor(conveyor);
        conveyor.EnterEditState();
    }

    public void DeselectConveyor()
    { 
        Collider conveyorCollider = conveyorManager.GetCurrentConveyor().GetComponentInChildren<Collider>();
        conveyorCollider.enabled = true;
        conveyorManager.SetCurrentConveyor(null);
    }

    public void AdjustPlacementHeight(float num)
    {
        placementHeight += num;
        Mathf.Clamp(placementHeight, 0.0f, 10.0f);
    }
}
