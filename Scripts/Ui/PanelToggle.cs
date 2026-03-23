using UnityEngine;

public class PanelToggle : MonoBehaviour
{
    [Header("Assign in Inspector")]
    [SerializeField] private GameObject panelA;
    [SerializeField] private GameObject panelBAlso;

    private bool isOpen;

    private void Awake()
    {
        if (panelA != null) panelA.SetActive(false);
        isOpen = false;
    }

    public void OnButtonClick()
    {
        if (!isOpen)
        {
            if (panelA != null) panelA.SetActive(true);
            isOpen = true;
        }
        else
        {
            if (panelA != null) panelA.SetActive(false);
            if (panelBAlso != null) panelBAlso.SetActive(false);
            isOpen = false;
        }
    }
}