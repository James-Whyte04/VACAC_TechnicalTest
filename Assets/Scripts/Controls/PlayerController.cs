using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] InputActionReference select;
    [SerializeField] InputActionReference moveCamera;
    [SerializeField] InputActionReference scrollWheel;
    [SerializeField] InputActionReference Rotate;
    PointerController pointerController;
    UIManager uiManager;
    

    private void Start()
    {
        pointerController = GetComponent<PointerController>();
        uiManager = FindAnyObjectByType<UIManager>();
    }

    private void OnEnable()
    {
        select.action.Enable();
        select.action.started += Select;
    }

    private void OnDisable()
    {
        select.action.started -= Select;
        select.action.Disable();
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
        if (pointerController.GetCurrentConveyor())
            pointerController.GetCurrentConveyor().EnterPlacedState();
        else if (pointerController.GetHoveredConveyor())
            /* Open UI widget that provides buttons such as edit, speed and name */
            uiManager.DisplayConveyorCanvas(pointerController.GetHoveredConveyor());
        else
            uiManager.RemoveConveyorCanvas();
    }
}
