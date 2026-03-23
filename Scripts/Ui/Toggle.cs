using UnityEngine;
using UnityEngine.UI;

public class Toggle : MonoBehaviour
{
    [Tooltip("Ссылка на GameObject Dropdown")]
    public GameObject dropdownObject;

    void Start()
    {
        if (dropdownObject == null)
            Debug.LogWarning("dropdownObject не установлен в инспекторе.");
    }
    public void ToggleDropdownObject()
    {
        if (dropdownObject == null) return;
        dropdownObject.SetActive(!dropdownObject.activeSelf);
    }
}