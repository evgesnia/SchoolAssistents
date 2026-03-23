using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectedTestRowUI : MonoBehaviour
{
    [SerializeField] private TMP_Text opisanieText;
    [SerializeField] private TMP_Text exText;
    [SerializeField] private Button deleteButton;

    public void Init(string opisanie, string exMultiline, Action onDelete)
    {
        if (opisanieText) opisanieText.text = opisanie ?? "";
        if (exText) exText.text = exMultiline ?? "";

        if (deleteButton)
        {
            deleteButton.onClick.RemoveAllListeners();
            deleteButton.onClick.AddListener(() => onDelete?.Invoke());
        }
    }
}