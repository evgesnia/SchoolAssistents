using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GotovTestUI : MonoBehaviour
{
    [SerializeField] private TMP_Text opisanieText;
    [SerializeField] private TMP_Text exText;
    [SerializeField] private Button startButton;

    private int _idtest;
    private Action<int> _onStart;

    public void Bind(int idtest, string opisanie, string exCombined, Action<int> onStart)
    {
        _idtest = idtest;
        _onStart = onStart;

        if (opisanieText) opisanieText.text = opisanie ?? "";
        if (exText) exText.text = exCombined ?? "";

        if (startButton)
        {
            startButton.onClick.RemoveAllListeners();
            startButton.onClick.AddListener(() => _onStart?.Invoke(_idtest));
        }
    }
}