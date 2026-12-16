using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] InputActionReference select;
    [SerializeField] InputActionReference moveCamera;
    [SerializeField] InputActionReference scrollWheel;
    [SerializeField] InputActionReference rotate;
    ConveyorManager conveyorManager;
    UIManager uiManager;
    

    private void Start()
    {
        conveyorManager = FindAnyObjectByType<ConveyorManager>();
        uiManager = FindAnyObjectByType<UIManager>();
    }

    private void OnEnable()
    {
        select.action.Enable();
        select.action.started += Select;
        rotate.action.Enable();
        rotate.action.started += Rotate;
    }

    private void OnDisable()
    {
        select.action.started -= Select;
        select.action.Disable();
        rotate.action.started -= Rotate;
        rotate.action.Disable();
    }

    private void Update()
    {
        if (EventSystem.current.IsPointerOverGameObject() && select.action.enabled)
            select.action.Disable();
        else if (!EventSystem.current.IsPointerOverGameObject() && !select.action.enabled) 
            select.action.Enable();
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
}
