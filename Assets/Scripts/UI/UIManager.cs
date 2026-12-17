using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[System.Serializable]
struct ConveyorUIEditorProperties 
{
    public TextMeshProUGUI conveyorCanvasText;
    public Conveyor displayedConveyor;
    public Slider conveyorSpeedSlider;
    public GameObject arrowPrefab;
    [NonSerialized] public GameObject arrowObject;
}

/* Class for all UI related functions */
public class UIManager : MonoBehaviour
{
    [SerializeField] Canvas gameplayCanvas;
    [SerializeField] Canvas settingsMenuCanvas;
    [SerializeField] Canvas controlsMenuCanvas;
    /* Conveyor Canvas Data */
    [SerializeField] Canvas conveyorCanvas;
    [SerializeField] ConveyorUIEditorProperties conveyorUIProperties;

    PointerController pointerController;
    ConveyorManager conveyorManager;
    List<Canvas> displayedCanvas = new List<Canvas>();

    private void Start()
    {
        pointerController = FindAnyObjectByType<PointerController>();
        CanvasToFocus(gameplayCanvas);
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
        if (conveyorCanvas.gameObject.activeInHierarchy)
            RemoveConveyorCanvas();
        conveyorUIProperties.displayedConveyor = conveyorToDisplay;
        Vector3 conveyorPosition = conveyorToDisplay.gameObject.transform.position;
        conveyorPosition.y += 1.5f;
        conveyorUIProperties.arrowObject = Instantiate(conveyorUIProperties.arrowPrefab, conveyorPosition, Quaternion.identity);
        conveyorUIProperties.conveyorCanvasText.text = "Conveyor";
        conveyorUIProperties.conveyorSpeedSlider.value = conveyorUIProperties.displayedConveyor.GetConveyorSpeed();
        conveyorCanvas.gameObject.SetActive(true);
    }

    public void RemoveConveyorCanvas()
    {
        conveyorUIProperties.displayedConveyor = null;
        Destroy(conveyorUIProperties.arrowObject);
        conveyorUIProperties.arrowObject = null;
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
        pointerController.SelectConveyor(conveyorUIProperties.displayedConveyor);
        RemoveConveyorCanvas();
    }

    public void SpawnConveyor(GameObject conveyorPrefab)
    {
        GameObject obj = Instantiate(conveyorPrefab, Vector3.zero, Quaternion.identity);
        pointerController.SelectConveyor(obj.GetComponent<Conveyor>());
    }

    public void DeleteConveyor()
    {
        if (!conveyorUIProperties.displayedConveyor)
        {
            Debug.LogWarning("UI Manager: displayed container is null, cannot delete null object.");
            return;
        }
        Destroy(conveyorUIProperties.displayedConveyor.gameObject);
        RemoveConveyorCanvas();
    }

    public void ReloadLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
