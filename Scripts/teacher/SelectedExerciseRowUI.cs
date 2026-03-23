using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class SelectedExerciseRowUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Button deleteButton;

    private Action onDelete;

    public void Init(string exerciseName, Action onDeleteCallback)
    {
        if (nameText != null) nameText.text = exerciseName;

        onDelete = onDeleteCallback;

        if (deleteButton != null)
        {
            deleteButton.onClick.RemoveAllListeners();
            deleteButton.onClick.AddListener(() => onDelete?.Invoke());
        }
    }
}