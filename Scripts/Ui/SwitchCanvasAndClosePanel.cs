using UnityEngine;

public class SwitchCanvasAndClosePanel : MonoBehaviour
{
    [Header("Close on click")]
    [SerializeField] private GameObject canvasToClose;
    [SerializeField] private GameObject panelToClose;
    [SerializeField] private GameObject panelToClose1;

    [Header("Open on click")]
    [SerializeField] private GameObject canvasToOpen;

    public void OnButtonClick()
    {
        if (canvasToClose != null) canvasToClose.SetActive(false);
        if (panelToClose != null) panelToClose.SetActive(false);
        if (panelToClose != null) panelToClose1.SetActive(false);

        if (canvasToOpen != null) canvasToOpen.SetActive(true);
    }
}