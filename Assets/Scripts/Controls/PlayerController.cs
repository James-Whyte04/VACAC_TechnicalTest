using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/* Class that handles player button inputs
 * Stored in the player camera */
public class PlayerController : MonoBehaviour
{
    [SerializeField] InputActionReference select;
    [SerializeField] InputActionReference moveCamera;
    [SerializeField] InputActionReference scrollWheel;
    [SerializeField] InputActionReference rotate;
    ConveyorManager conveyorManager;
    PointerController pointerController;
    UIManager uiManager;
    float cameraSensitivity = 2.0f;
    bool isControllingCamera = false;
    

    private void Start()
    {
        conveyorManager = FindAnyObjectByType<ConveyorManager>();
        pointerController = GetComponent<PointerController>();
        uiManager = FindAnyObjectByType<UIManager>();
    }

    private void OnEnable()
    {
        select.action.Enable();
        select.action.started += Select;
        rotate.action.Enable();
        rotate.action.started += Rotate;
        moveCamera.action.Enable();
        moveCamera.action.started += MoveCamera;
        moveCamera.action.canceled += MoveCamera;
        scrollWheel.action.Enable();
        scrollWheel.action.started += AdjustConveyorPlacementHeight;
    }

    private void OnDisable()
    {
        select.action.started -= Select;
        select.action.Disable();
        rotate.action.started -= Rotate;
        rotate.action.Disable();
        moveCamera.action.started -= MoveCamera;
        moveCamera.action.canceled -= MoveCamera;
        moveCamera.action.Disable();
        scrollWheel.action.started -= AdjustConveyorPlacementHeight;
        scrollWheel.action.Disable();
    }

    private void Update()
    {
        if (EventSystem.current.IsPointerOverGameObject() && select.action.enabled)
            select.action.Disable();
        else if (!EventSystem.current.IsPointerOverGameObject() && !select.action.enabled) 
            select.action.Enable();
        if (isControllingCamera)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            Quaternion cameraYaw = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            Vector3 cameraMovement = cameraYaw * new Vector3(-mouseDelta.x, 0f, -mouseDelta.y);
            transform.position += cameraMovement * cameraSensitivity * Time.deltaTime;
        }
    }

    void Select(InputAction.CallbackContext action)
    {
        if (conveyorManager.GetCurrentConveyor())
            conveyorManager.PlaceCurrentConveyor();
        else if (conveyorManager.GetHoveredConveyor())
            /* Open UI widget that provides buttons such as edit, speed and name */
            uiManager.DisplayConveyorCanvas(conveyorManager.GetHoveredConveyor());
        else
            uiManager.RemoveConveyorCanvas();
    }

    void Rotate(InputAction.CallbackContext action)
    {
        if (!conveyorManager.GetCurrentConveyor()) 
            return;
        conveyorManager.GetCurrentConveyor().RotateConveyor();
    }

    void MoveCamera(InputAction.CallbackContext action)
    {
        if (action.ReadValue<float>() > 0)
            isControllingCamera = true;
        else
            isControllingCamera = false;
    }

    void AdjustConveyorPlacementHeight(InputAction.CallbackContext action)
    {
        pointerController.AdjustPlacementHeight(action.ReadValue<Vector2>().y);
    }
}
