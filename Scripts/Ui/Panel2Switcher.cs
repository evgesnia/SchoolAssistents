using UnityEngine;

public class Panel2Switcher : MonoBehaviour
{
    [Header("Панели")]
    public GameObject panelToClose;
    public GameObject panelToClose1;
    public GameObject panelToOpen;

    public void SwitchPanels()
    {
        if (panelToClose != null)
            panelToClose.SetActive(false);

        if (panelToClose != null)
            panelToClose1.SetActive(false);

        if (panelToOpen != null)
            panelToOpen.SetActive(true);
    }
}