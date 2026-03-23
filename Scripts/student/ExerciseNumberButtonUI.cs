using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExerciseNumberButtonUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text label;

    private int exIndex;
    private System.Action<int> onClick;

    public void Init(int index, System.Action<int> click)
    {
        exIndex = index;
        onClick = click;

        if (label) label.text = (index + 1).ToString();

        if (!button) button = GetComponent<Button>();
        if (button)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick?.Invoke(exIndex));
        }
    }
}