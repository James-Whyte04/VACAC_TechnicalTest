using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
struct ConveyorUIProperties 
{
    public TextMeshProUGUI conveyorCanvasText;
    public Conveyor displayedConveyor;
    public Slider conveyorSpeedSlider;
}


public class UIManager : MonoBehaviour
{
    [SerializeField] Canvas gameplayCanvas;
    [SerializeField] Canvas settingsMenuCanvas;
    [SerializeField] Canvas controlsMenuCanvas;
    /* Conveyor Canvas Data */
    [SerializeField] Canvas conveyorCanvas;
    [SerializeField] ConveyorUIProperties conveyorUIProperties;

    PointerController pointerController;
    List<Canvas> displayedCanvas = new List<Canvas>();

    private void Start()
    {
        pointerController = FindAnyObjectByType<PointerController>();
    }

    public void CanvasToFocus(Canvas canvas)
    {
        RemoveAllDisplayedCanvas();
        canvas.gameObject.SetActive(true);
        displayedCanvas.Add(canvas);
    }
    public void RemoveAllDisplayedCanvas()
    {
        foreach (var canvas in displayedCanvas)
            canvas.gameObject.SetActive(false);
        displayedCanvas.Clear();
    }

    public void DisplayGameplayCanvas() { CanvasToFocus(gameplayCanvas); }
    public void DisplaySettingsCanvas() { CanvasToFocus(settingsMenuCanvas); }
    public void DisplayControlsCanvas() { CanvasToFocus(controlsMenuCanvas); }
 
    /* Conveyor Canvas functions */
    public void DisplayConveyorCanvas(Conveyor conveyorToDisplay) 
    {
        /* Add a number above or onto each conveyor, to represent its index */
        conveyorUIProperties.displayedConveyor = conveyorToDisplay;
        conveyorUIProperties.conveyorCanvasText.text = "Conveyor";
        conveyorUIProperties.conveyorSpeedSlider.value = conveyorUIProperties.displayedConveyor.GetConveyorSpeed();
        conveyorCanvas.gameObject.SetActive(true);
    }

    public void RemoveConveyorCanvas()
    {
        conveyorUIProperties.displayedConveyor = null;
        conveyorCanvas.gameObject.SetActive(false);
    }

    public void ChangeConveyorSpeed(float speed)
    {
        if (!conveyorUIProperties.displayedConveyor) 
            return;
        conveyorUIProperties.displayedConveyor.SetConveyorSpeed(speed);
    }

    public void EditConveyor()
    {
        if (!conveyorUIProperties.displayedConveyor) 
            return;
        Debug.Log("EDITING CONVEYOR");
        pointerController.SelectConveyor(conveyorUIProperties.displayedConveyor);
    }
}
