using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

[System.Serializable]
public class TestError
{
    public bool isError;
    public string errorText;
}

[System.Serializable]
public class TestItem
{
    public int idtest;
    public int id_createtest;
    public int idTeacher; 
    public int type;
    public string opisanie;
    public string @object;
    public string statysTest;
}

[System.Serializable]
public class GetTestsResponse
{
    public TestError error;
    public TestItem[] items;
}

public class TestsLoader : MonoBehaviour
{
    [Header("URL до scheduledTest.php")]
    [SerializeField] private string getTestUrl = "http://localhost/scheduledTest.php";

    [Header("Prefabs")]
    [SerializeField] private TestRowUI rowPrefab;
    [SerializeField] private GameObject uiPanelPrefab;

    [Header("Parent")]
    [SerializeField] private Transform rowsParent;

    [Header("Панели на сцене")]
    [SerializeField] private GameObject currentPanel;
    [SerializeField] private GameObject nextPanelType0;
    [SerializeField] private GameObject nextPanelType1;

    [Header("Менеджеры тестов")]
    [SerializeField] private PointManager pointManager;
    [SerializeField] private TestManager testManagerType0;
    [SerializeField] private TestManagerChoice testManagerType1;

    [Header("Dropdown объектов")]
    [SerializeField] private TMP_Dropdown objectsDropdown;

    [Header("Dropdown статуса теста")]
    [SerializeField] private TMP_Dropdown statusDropdown;

    private readonly List<GameObject> spawnedRows = new List<GameObject>();
    private List<TestItem> allItems = new List<TestItem>();

    private int currentUserId;
    private string currentClassroom;

    private Coroutine autoRefreshCoroutine;
    [SerializeField] private float refreshInterval = 30f;

    private void Start()
    {
        LoadTestForCurrentUser();

        if (objectsDropdown != null)
            objectsDropdown.onValueChanged.AddListener(OnFilterChanged);

        if (statusDropdown != null)
            statusDropdown.onValueChanged.AddListener(OnFilterChanged);

        autoRefreshCoroutine = StartCoroutine(AutoRefreshCoroutine());
    }

    private void OnDestroy()
    {
        if (autoRefreshCoroutine != null)
            StopCoroutine(autoRefreshCoroutine);

        if (objectsDropdown != null)
            objectsDropdown.onValueChanged.RemoveListener(OnFilterChanged);

        if (statusDropdown != null)
            statusDropdown.onValueChanged.RemoveListener(OnFilterChanged);
    }

    public void LoadTestForCurrentUser()
    {
        var userData = WebManagerStudent.userData;

        if (userData == null || userData.playerData == null)
        {
            Debug.LogError("Сцена с логином должна отработать раньше.");
            return;
        }

        int userID = userData.playerData.id;
        string classroom = userData.playerData.classroom;

        currentUserId = userID;
        currentClassroom = classroom;

        if (testManagerType0 != null) testManagerType0.SetUserId(currentUserId);
        if (testManagerType1 != null) testManagerType1.SetUserId(currentUserId);
        if (pointManager != null) pointManager.SetUserId(currentUserId);

        StartCoroutine(LoadTestCoroutine(userID, classroom));
    }

    private IEnumerator AutoRefreshCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(refreshInterval);

            if (currentUserId == 0 || string.IsNullOrEmpty(currentClassroom))
                continue;

            Debug.Log("Автообновление тестов...");

            StartCoroutine(LoadTestCoroutine(currentUserId, currentClassroom));
        }
    }
public void StartSelectedTest(TestItem item, GameObject listPanel, GameObject panel0, GameObject panel1)
    {
        if (panel0 != null) panel0.SetActive(false);
        if (panel1 != null) panel1.SetActive(false);

        if (listPanel != null) listPanel.SetActive(false);

        if (item.type == 1)
        {
            if (panel1 != null) panel1.SetActive(true);

            if (testManagerType1 == null)
            {
                Debug.LogError("testManagerType1 не назначен в TestsLoader");
                return;
            }

            testManagerType1.StartTestById(item.idtest, item.idTeacher);
        }
        else
        {
            if (panel0 != null) panel0.SetActive(true);

            if (testManagerType0 == null)
            {
                Debug.LogError("testManagerType0 не назначен в TestsLoader");
                return;
            }

            testManagerType0.StartTestById(item.idtest, item.idTeacher);
        }
    }

    private IEnumerator LoadTestCoroutine(int userID, string classroom)
    {
        WWWForm form = new WWWForm();
        form.AddField("userID", userID);
        form.AddField("classroom", classroom);

        using (UnityWebRequest www = UnityWebRequest.Post(getTestUrl, form))
        {
            yield return www.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            if (www.result != UnityWebRequest.Result.Success)
#else
            if (www.isNetworkError || www.isHttpError)
#endif
            {
                Debug.LogError("getTest network/http error: " + www.error);
                yield break;
            }

            string json = www.downloadHandler.text;
            Debug.Log("getTest raw response: " + json);

            if (string.IsNullOrEmpty(json) ||
                (!json.TrimStart().StartsWith("{") && !json.TrimStart().StartsWith("[")))
            {
                Debug.LogError("Ответ сервера не похож на JSON. Проверь PHP (var_dump/echo/ошибки).");
                yield break;
            }

            GetTestsResponse resp;
            try
            {
                resp = JsonUtility.FromJson<GetTestsResponse>(json);
            }
            catch (System.Exception e)
            {
                Debug.LogError("JSON parse error: " + e.Message);
                yield break;
            }

            if (resp == null)
            {
                Debug.LogError("JSON parse returned null. Проверь структуру JSON.");
                yield break;
            }

            if (resp.error != null && resp.error.isError)
            {
                Debug.LogError("getTest logical error: " + resp.error.errorText);
                yield break;
            }

            ClearOldItems();

            if (resp.items == null || resp.items.Length == 0)
            {
                Debug.Log("Тесты не найдены.");
                allItems = new List<TestItem>();
            }

            allItems = resp.items.ToList();

            RebuildRowsByCurrentFilter();
        }
    }

    public void OnCalculatePointsButton()
    {
        if (pointManager != null)
            pointManager.CalculatePoints();
        else
            Debug.LogWarning("PointManager не назначен в инспекторе.");
    }

    private void ClearOldItems()
    {
        foreach (var go in spawnedRows)
        {
            if (go != null)
                Destroy(go);
        }

        spawnedRows.Clear();
    }

    private void OnFilterChanged(int _)
    {
        RebuildRowsByCurrentFilter();
    }

    private void RebuildRowsByCurrentFilter()
    {
        if (rowPrefab == null || rowsParent == null)
        {
            Debug.LogError("rowPrefab или rowsParent не назначены в инспекторе.");
            return;
        }

        ClearOldItems();

        if (allItems == null || allItems.Count == 0)
            return;


        string selectedObject = null;

        if (objectsDropdown != null && objectsDropdown.options.Count > 0)
        {

            if (objectsDropdown.value > 0)
                selectedObject = objectsDropdown.options[objectsDropdown.value].text;
        }

        string selectedStatus = null;

        if (statusDropdown != null && statusDropdown.options.Count > 0)
        {

            if (statusDropdown.value > 0)
                selectedStatus = statusDropdown.options[statusDropdown.value].text;
        }

        IEnumerable<TestItem> filtered = allItems;

        if (!string.IsNullOrEmpty(selectedObject))
            filtered = filtered.Where(i => i.@object == selectedObject);

        if (!string.IsNullOrEmpty(selectedStatus))
            filtered = filtered.Where(i => i.statysTest == selectedStatus);

        filtered = filtered.OrderBy(i => i.opisanie);

        foreach (var item in filtered)
        {
            TestRowUI row = Instantiate(rowPrefab, rowsParent);
            spawnedRows.Add(row.gameObject);

            row.Setup(item, this);
            row.SetPanels(currentPanel, nextPanelType0, nextPanelType1);

            if (uiPanelPrefab != null)
            {
                GameObject panel = Instantiate(uiPanelPrefab, rowsParent);
                spawnedRows.Add(panel);
            }
        }
    }
}