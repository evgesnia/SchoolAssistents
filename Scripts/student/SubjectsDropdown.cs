using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class SubjectsDropdown : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdown;

    private void Awake()
    {
        if (dropdown == null)
            dropdown = GetComponent<TMP_Dropdown>();

        dropdown.ClearOptions();

        var subjects = new List<string>
        {
            "все предметы",
            "Математика",
            "Русский язык",
            "История"
        };

        dropdown.AddOptions(subjects);
        dropdown.value = 0;
        dropdown.RefreshShownValue();
    }
}