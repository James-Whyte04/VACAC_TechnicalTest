using UnityEngine;
using UnityEngine.InputSystem;

public class PointerController : MonoBehaviour
{
    /* currentConveyor refers to the conveyor the pointer is manipulating
     * hoveredConveyor refers to the conveyor the pointer is hovering over */
    ConveyorManager conveyorManager;
    [SerializeField] Conveyor currentConveyor;
    [SerializeField] Conveyor hoveredConveyor;
    float placementHeight;
    
    [SerializeField] GameObject conveyorPrefab;
    [SerializeField] Transform zeroTransform;
    [SerializeField] LayerMask uiLayer;
    private void Start()
    {
        conveyorManager = FindAnyObjectByType<ConveyorManager>();
        
        /* PLACEHOLDER CODE FOR TESTING */
        GameObject obj = Instantiate(conveyorPrefab, zeroTransform.position, Quaternion.identity);
        SelectConveyor(obj.GetComponent<Conveyor>());
        /* END OF PLACEHOLDER CODE */
    }

    private void LateUpdate()
    {
        Ray pointerRay = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane horizontalPlane = new Plane(Vector3.up, new Vector3(0.0f, placementHeight, 0.0f));

        /* Physics Raycast to check if pointer is hovering over a conveyor */
        if (Physics.Raycast(pointerRay, out RaycastHit hit, 1000.0f))
        {
            if (hit.collider.gameObject.layer == uiLayer) Debug.Log("UI HIT");
            if (hit.collider.gameObject.GetComponentInParent<Conveyor>())
            {
                hoveredConveyor = hit.collider.gameObject.GetComponentInParent<Conveyor>();
                if (currentConveyor && hoveredConveyor)
                    conveyorManager.CalculateClosestConveyorPoint(hit.point, currentConveyor, hoveredConveyor);
            }
            else if (currentConveyor != null && currentConveyor.IsSnapped())
            {
                hoveredConveyor = null;
                currentConveyor.UnsnapFromPosition();
            }
        }
        else
        {
            hoveredConveyor = null;
            if (currentConveyor != null && currentConveyor.IsSnapped())
                currentConveyor.UnsnapFromPosition();
        }

        /* Plane Raycast provides a fixed height for the currentConveyor */
        if (currentConveyor != null && !currentConveyor.IsSnapped())
        {
            if (horizontalPlane.Raycast(pointerRay, out float pos))
            {
                Vector3 worldPosition = pointerRay.GetPoint(pos);
                Debug.Log(worldPosition);
                currentConveyor.gameObject.transform.position = worldPosition;
            }
        }
    }

    public void SelectConveyor(Conveyor conveyor)
    {
        currentConveyor = conveyor;
        Collider conveyorCollider = currentConveyor.GetComponentInChildren<Collider>();
        if (conveyor.IsSnapped())
            conveyor.UnsnapFromPosition();
        conveyorCollider.enabled = false;
    }

    public void DeselectConveyor()
    { 
        Collider conveyorCollider = currentConveyor.GetComponentInChildren<Collider>();
        conveyorCollider.enabled = true;
        currentConveyor = null;
    }

    public Conveyor GetCurrentConveyor() { return currentConveyor; }
    public Conveyor GetHoveredConveyor() { return hoveredConveyor; }

    /*
    Cast a ray from mouse into world space
    first check if currentConveyor = null:
        TRUE:
        check if user is colliding with a conveyor:
            TRUE: 
            Check if mouse is pressed:
                TRUE:
                select the currentConveyor --> event for UI
        FALSE:
        connect currentConveyor to closest free side
     */
}
