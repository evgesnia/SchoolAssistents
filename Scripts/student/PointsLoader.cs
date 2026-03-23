using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class PointsLoader : MonoBehaviour
{
    [Header("URL до getPoints.php")]
    [SerializeField] private string getPointsUrl = "http://localhost/getPoints.php";

    [Header("UI")]
    [SerializeField] private TMP_Dropdown objectDropdown;

    [Header("Prefabs")]
    [SerializeField] private PointRowUI rowPrefab;
    [SerializeField] private GameObject uiPanelPrefab;

    [Header("Parent")]
    [SerializeField] private Transform rowsParent;

    [Header("Auto refresh")]
    [SerializeField] private float refreshInterval = 30f;

    private readonly List<GameObject> spawnedRows = new List<GameObject>();

    private int currentUserId;
    private SubjectPointsItem[] loadedItems;

    private Coroutine refreshCoroutine;
    private bool isLoading;

    private void OnEnable()
    {
        StartAutoRefresh();
    }

    private void OnDisable()
    {
        StopAutoRefresh();
    }

    private void Start(){}

    private void StartAutoRefresh()
    {
        if (refreshCoroutine != null) return;
        refreshCoroutine = StartCoroutine(AutoRefreshLoop());
    }

    private void StopAutoRefresh()
    {
        if (refreshCoroutine == null) return;
        StopCoroutine(refreshCoroutine);
        refreshCoroutine = null;
    }

    private IEnumerator AutoRefreshLoop()
    {
        LoadPointsForCurrentUser();

        while (true)
        {
            yield return new WaitForSeconds(refreshInterval);
            LoadPointsForCurrentUser();
        }
    }

    public void LoadPointsForCurrentUser()
    {
        if (isLoading) return;

        var userData = WebManagerStudent.userData;
        if (userData == null || userData.playerData == null)
        {
            Debug.LogError("UserData is null. Сцена с логином должна отработать раньше.");
            return;
        }

        currentUserId = userData.playerData.id;
        StartCoroutine(LoadPointsCoroutine(currentUserId));
    }

    private IEnumerator LoadPointsCoroutine(int userID)
    {
        isLoading = true;

        WWWForm form = new WWWForm();
        form.AddField("userID", userID);

        using (UnityWebRequest www = UnityWebRequest.Post(getPointsUrl, form))
        {
            yield return www.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            if (www.result != UnityWebRequest.Result.Success)
#else
            if (www.isNetworkError || www.isHttpError)
#endif
            {
                Debug.LogError("getPoints network/http error: " + www.error);
                isLoading = false;
                yield break;
            }

            string json = www.downloadHandler.text;
            Debug.Log("getPoints raw response: " + json);

            if (string.IsNullOrEmpty(json) ||
                (!json.TrimStart().StartsWith("{") && !json.TrimStart().StartsWith("[")))
            {
                Debug.LogError("Ответ сервера не похож на JSON. Проверь getPoints.php.");
                isLoading = false;
                yield break;
            }

            GetPointsResponse resp;
            try
            {
                resp = JsonUtility.FromJson<GetPointsResponse>(json);
            }
            catch (System.Exception e)
            {
                Debug.LogError("JSON parse error: " + e.Message);
                isLoading = false;
                yield break;
            }

            if (resp == null)
            {
                Debug.LogError("JSON parse returned null. Проверь структуру JSON.");
                isLoading = false;
                yield break;
            }

            if (resp.error != null && resp.error.isError)
            {
                Debug.LogError("getPoints logical error: " + resp.error.errorText);
                isLoading = false;
                yield break;
            }

            ClearOldItems();

            if (resp.items == null || resp.items.Length == 0)
            {
                Debug.Log("Оценки не найдены.");
                SetupDropdown(System.Array.Empty<SubjectPointsItem>());
                isLoading = false;
                yield break;
            }

            loadedItems = resp.items;
            SetupDropdown(loadedItems);

            ShowItemsFilteredByDropdown();
        }

        isLoading = false;
    }

    private void ClearOldItems()
    {
        foreach (GameObject go in spawnedRows)
        {
            if (go != null) Destroy(go);
        }
        spawnedRows.Clear();
    }

    private void SetupDropdown(SubjectPointsItem[] items)
    {
        if (objectDropdown == null) return;

        objectDropdown.ClearOptions();

        List<string> options = new List<string> { "Все предметы" };

        if (items != null)
        {
            var distinctSubjects = items
                .Select(i => i.@object)
                .Distinct()
                .OrderBy(s => s);

            options.AddRange(distinctSubjects);
        }

        objectDropdown.AddOptions(options);

        objectDropdown.onValueChanged.RemoveAllListeners();
        objectDropdown.onValueChanged.AddListener(OnDropdownChanged);

        objectDropdown.value = 0;
        objectDropdown.RefreshShownValue();
    }

    private void OnDropdownChanged(int index)
    {
        ShowItemsFilteredByDropdown();
    }

    private void ShowItemsFilteredByDropdown()
    {
        if (loadedItems == null || loadedItems.Length == 0)
        {
            ClearOldItems();
            return;
        }

        ClearOldItems();

        IEnumerable<SubjectPointsItem> toShow = loadedItems;

        if (objectDropdown != null && objectDropdown.options.Count > 0)
        {
            string selected = objectDropdown.options[objectDropdown.value].text;
            if (!string.IsNullOrEmpty(selected) && selected != "Все предметы")
                toShow = toShow.Where(i => i.@object == selected);
        }

        toShow = toShow.OrderBy(i => i.@object);

        foreach (var item in toShow)
        {
            PointRowUI row = Instantiate(rowPrefab, rowsParent);
            spawnedRows.Add(row.gameObject);
            row.Setup(item);

            if (uiPanelPrefab != null)
            {
                GameObject panel = Instantiate(uiPanelPrefab, rowsParent);
                spawnedRows.Add(panel);
            }
        }
    }
}