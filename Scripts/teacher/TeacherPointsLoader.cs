using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;

public class TeacherPointsLoader : MonoBehaviour
{
    [Header("URL до getTeacherPoints.php")]
    [SerializeField] private string getPointsUrl = "http://localhost/getTeacherPoints.php";

    [Header("Prefabs")]
    [SerializeField] private FioRowUI rowPrefab;
    [SerializeField] private GameObject uiPanelPrefab;

    [Header("Parent")]
    [SerializeField] private Transform rowsParent;

    private readonly List<GameObject> spawnedRows = new List<GameObject>();

    private int currentTeacherId;
    private SubjectPointsItem[] loadedItems;
    [SerializeField] private TMP_Dropdown classDropdownTMP;

    private void Start()
    {
        if (classDropdownTMP != null)
            classDropdownTMP.onValueChanged.AddListener(_ => LoadPointsForCurrentTeacher());
    }
    private string GetSelectedClass()
{
    if (classDropdownTMP != null)
        return classDropdownTMP.options[classDropdownTMP.value].text.Trim();

    Debug.LogError("Class dropdown is not assigned.");
    return "";
}
    public void LoadPointsForCurrentTeacher()
{
    var tData = WebManagerTeacher.tData;
    if (tData?.teacherData == null)
    {
        Debug.LogError("TeacherData is null.");
        return;
    }

    currentTeacherId = tData.teacherData.id;

    string selectedClass = GetSelectedClass();
    if (string.IsNullOrEmpty(selectedClass) || selectedClass == "Выберите класс")
        return;

    StartCoroutine(LoadPointsCoroutine(currentTeacherId, selectedClass));
}

    private IEnumerator LoadPointsCoroutine(int teacherID, string classroom)
    {
        WWWForm form = new WWWForm();
    form.AddField("teacherID", teacherID);
    form.AddField("classroom", classroom);

        using (UnityWebRequest www = UnityWebRequest.Post(getPointsUrl, form))
        {
            yield return www.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            if (www.result != UnityWebRequest.Result.Success)
#else
            if (www.isNetworkError || www.isHttpError)
#endif
            {
                Debug.LogError("getTeacherPoints network/http error: " + www.error);
                yield break;
            }

            string json = www.downloadHandler.text;
            Debug.Log("getTeacherPoints raw response: " + json);

            if (string.IsNullOrEmpty(json) ||
                (!json.TrimStart().StartsWith("{") && !json.TrimStart().StartsWith("[")))
            {
                Debug.LogError("Ответ сервера не похож на JSON. Проверь getTeacherPoints.php.");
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
                yield break;
            }

            if (resp == null)
            {
                Debug.LogError("JSON parse returned null. Проверь структуру JSON.");
                yield break;
            }

            if (resp.error != null && resp.error.isError)
            {
                Debug.LogError("getTeacherPoints logical error: " + resp.error.errorText);
                yield break;
            }

            ClearOldItems();

            if (resp.items == null || resp.items.Length == 0)
            {
                Debug.Log("Оценки не найдены.");
                yield break;
            }

            loadedItems = resp.items;

            ShowAllItems();
        }
    }

    private void ClearOldItems()
    {
        foreach (GameObject go in spawnedRows)
        {
            if (go != null)
                Destroy(go);
        }
        spawnedRows.Clear();
    }

    private void ShowAllItems()
    {
        if (loadedItems == null || loadedItems.Length == 0)
            return;

        foreach (var item in loadedItems)
        {
            if (rowPrefab != null && rowsParent != null)
            {
                FioRowUI row = Instantiate(rowPrefab, rowsParent);
                spawnedRows.Add(row.gameObject);

                row.Setup(item);
            }

            if (uiPanelPrefab != null && rowsParent != null)
            {
                GameObject panel = Instantiate(uiPanelPrefab, rowsParent);
                spawnedRows.Add(panel);
            }
        }
    }
}