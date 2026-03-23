using UnityEngine;

public class PanelSwitcher : MonoBehaviour
{
    [Header("Панели")]
    public GameObject panelToClose;
    public GameObject panelToOpen;

    public void SwitchPanels()
    {
        if (panelToClose != null)
            panelToClose.SetActive(false);

        if (panelToOpen != null)
            panelToOpen.SetActive(true);
    }
}