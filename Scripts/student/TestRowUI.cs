using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TestRowUI : MonoBehaviour
{
    [SerializeField] private TMP_Text opisanieText;
    [SerializeField] private TMP_Text objectText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Button startButton;

    private TestItem currentItem;
    private TestsLoader loader;

    private GameObject listPanel;
    private GameObject nextPanelType0;
    private GameObject nextPanelType1;

    public void Setup(TestItem item, TestsLoader testsLoader)
    {
        currentItem = item;
        loader = testsLoader;

        if (opisanieText != null) opisanieText.text = item.opisanie;
        if (objectText != null) objectText.text = item.@object;
        if (statusText != null) statusText.text = item.statysTest;

        bool isCompleted = IsCompletedStatus(item.statysTest);

        if (startButton != null)
        {
            startButton.onClick.RemoveAllListeners();
            startButton.gameObject.SetActive(!isCompleted);

            if (!isCompleted)
                startButton.onClick.AddListener(OnStartButtonClicked);
        }
    }

    public void SetPanels(GameObject currentListPanel, GameObject next0, GameObject next1)
    {
        listPanel = currentListPanel;
        nextPanelType0 = next0;
        nextPanelType1 = next1;
    }

    private void OnStartButtonClicked()
    {
        if (loader == null)
        {
            Debug.LogWarning("TestsLoader не назначен на " + gameObject.name);
            return;
        }

        loader.StartSelectedTest(currentItem, listPanel, nextPanelType0, nextPanelType1);
    }

    private bool IsCompletedStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status)) return false;
        status = status.Trim();

        if (string.Equals(status, "Выполнено", System.StringComparison.OrdinalIgnoreCase))
            return true;

        if (status == "1") return true;

        return false;
    }
}