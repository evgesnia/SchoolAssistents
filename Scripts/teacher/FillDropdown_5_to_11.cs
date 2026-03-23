using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FillDropdown_5_to_11 : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown dropdown;
    [SerializeField] private string placeholderText = "Выберите класс";

    private void Awake()
    {
        if (dropdown == null)
            dropdown = GetComponent<TMP_Dropdown>();
    }

    private void Start()
    {
        Fill();
    }

    public void Fill()
    {
        if (dropdown == null)
        {
            Debug.LogError("TMP_Dropdown не назначен.");
            return;
        }

        dropdown.ClearOptions();

        var options = new List<TMP_Dropdown.OptionData>();

        options.Add(new TMP_Dropdown.OptionData(placeholderText));

        for (int i = 5; i <= 11; i++)
            options.Add(new TMP_Dropdown.OptionData(i.ToString()));

        dropdown.AddOptions(options);

        dropdown.value = 0;
        dropdown.RefreshShownValue();
    }

    public bool TryGetSelectedClass(out int selectedClass)
    {
        selectedClass = 0;

        if (dropdown == null) return false;

        if (dropdown.value <= 0) return false;

        return int.TryParse(dropdown.options[dropdown.value].text, out selectedClass);
    }
}