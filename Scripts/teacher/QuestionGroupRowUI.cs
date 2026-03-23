
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestionGroupRowUI : MonoBehaviour
{
    [SerializeField] private TMP_Text opisanieText;
    [SerializeField] private TMP_Text exText;
    [SerializeField] private Button selectButton;

    public void Init(string opisanie, string exMultiline, Action onSelect)
    {
        if (opisanieText) opisanieText.text = opisanie ?? "";
        if (exText) exText.text = exMultiline ?? "";

        if (selectButton)
        {
            selectButton.onClick.RemoveAllListeners();
            selectButton.onClick.AddListener(() => onSelect?.Invoke());
        }
    }
}