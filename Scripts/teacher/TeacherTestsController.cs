using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class TeacherTestsController : MonoBehaviour
{
    [Header("API")]
    [SerializeField] private string apiUrl = "http://localhost/get_questions_groups.php";

    [Header("Dropdown (фильтр списка tests из questions)")]
    [SerializeField] private TMP_Dropdown classFilterDropdown;

    [Header("Dropdown (класс для отправки в createtest)")]
    [SerializeField] private TMP_Dropdown sendClassDropdown;

    [Header("ScrollView 1: список тестов")]
    [SerializeField] private Transform testsContent;
    [SerializeField] private QuestionGroupRowUI testRowPrefab;

    [Header("ScrollView 2: выбранные тесты")]
    [SerializeField] private Transform selectedContent;
    [SerializeField] private SelectedTestRowUI selectedRowPrefab;

    [Header("Buttons")]
    [SerializeField] private UnityEngine.UI.Button sendButton;

    [Header("Префаб объекта после строки")]
[SerializeField] private Transform afterRowPrefab;
[SerializeField] private Transform afterSelectedRowPrefab;
    
private readonly List<Transform> spawnedAfterRows = new();
private readonly List<Transform> spawnedAfterSelectedRows = new();
    private const string PrefKey = "SelectedIdTests";

    [Serializable] public class TestsResponse { public bool isError; public string errorText; public List<TestGroup> tests; }
    [Serializable] public class TestGroup { public int idtest; public string opisanie; public List<string> exList; }

    private readonly List<QuestionGroupRowUI> spawnedRows = new();
    private readonly List<SelectedTestRowUI> spawnedSelectedRows = new();

    private List<TestGroup> loaded = new();
    private readonly HashSet<int> selectedIdtests = new();

    private void Start()
    {
        if (classFilterDropdown)
        {
            classFilterDropdown.onValueChanged.RemoveAllListeners();
            classFilterDropdown.onValueChanged.AddListener(_ => Reload());
        }

        if (sendButton)
            sendButton.onClick.AddListener(OnSendClicked);

        LoadSelectedFromPrefs();
        RedrawSelectedPanel();
        Reload();
    }

    private void Reload()
    {
        StopAllCoroutines();
        StartCoroutine(LoadGroupedTests());
    }

    private string GetDropdownText(TMP_Dropdown dd)
    {
        if (!dd || dd.options == null || dd.options.Count == 0) return "";
        int i = Mathf.Clamp(dd.value, 0, dd.options.Count - 1);
        return (dd.options[i].text ?? "").Trim();
    }

    private IEnumerator LoadGroupedTests()
{
    string cls = GetDropdownText(classFilterDropdown);
    if (string.IsNullOrWhiteSpace(cls) || cls.Equals("Выберите класс", StringComparison.OrdinalIgnoreCase))
        yield break;

    int teacherId = WebManagerTeacher.tData.teacherData.id;
    if (teacherId <= 0)
    {
        Debug.LogError("teacherID не задан/невалиден");
        yield break;
    }

    WWWForm form = new WWWForm();
    form.AddField("type", "getQuestionsGrouped");
    form.AddField("class", cls);
    form.AddField("teacherID", teacherId);

    using var req = UnityWebRequest.Post(apiUrl, form);
    yield return req.SendWebRequest();

    if (req.result != UnityWebRequest.Result.Success)
    {
        Debug.LogError("LoadGroupedTests error: " + req.error);
        Debug.LogError(req.downloadHandler.text);
        yield break;
    }

    var json = req.downloadHandler.text;
    TestsResponse resp;

    try { resp = JsonUtility.FromJson<TestsResponse>(json); }
    catch (Exception e) { Debug.LogError("JSON parse: " + e + "\n" + json); yield break; }

    if (resp == null || resp.isError)
    {
        Debug.LogError("Server error: " + (resp != null ? resp.errorText : "resp null"));
        yield break;
    }

    loaded = resp.tests ?? new List<TestGroup>();
    RedrawTestsPanel();
}

    private void RedrawTestsPanel()
{
    foreach (var r in spawnedRows) if (r) Destroy(r.gameObject);
    spawnedRows.Clear();

    foreach (var a in spawnedAfterRows) if (a) Destroy(a.gameObject);
    spawnedAfterRows.Clear();

    if (!testRowPrefab || !testsContent) return;

    foreach (var t in loaded)
    {
        var row = Instantiate(testRowPrefab, testsContent);
        spawnedRows.Add(row);

        string exMultiline = BuildExMultiline(t.exList);

        row.Init(t.opisanie, exMultiline, () =>
        {
            selectedIdtests.Add(t.idtest);
            SaveSelectedToPrefs();
            RedrawSelectedPanel();
        });

        if (afterRowPrefab)
        {
            var after = Instantiate(afterRowPrefab, testsContent);
            spawnedAfterRows.Add(after);
        }
    }
}

    private void RedrawSelectedPanel()
{
    foreach (var r in spawnedSelectedRows) if (r) Destroy(r.gameObject);
    spawnedSelectedRows.Clear();

    foreach (var a in spawnedAfterSelectedRows) if (a) Destroy(a.gameObject);
    spawnedAfterSelectedRows.Clear();

    if (!selectedRowPrefab || !selectedContent) return;

    foreach (int idtest in selectedIdtests.OrderBy(x => x))
    {
        var fromLoaded = loaded.FirstOrDefault(x => x.idtest == idtest);

        string opis = fromLoaded != null ? fromLoaded.opisanie : $"idtest: {idtest}";
        string exML = fromLoaded != null ? BuildExMultiline(fromLoaded.exList) : "";

        var row = Instantiate(selectedRowPrefab, selectedContent);
        spawnedSelectedRows.Add(row);

        int localId = idtest;
        row.Init(opis, exML, () =>
        {
            selectedIdtests.Remove(localId);
            SaveSelectedToPrefs();
            RedrawSelectedPanel();
        });

        if (afterSelectedRowPrefab)
        {
            var after = Instantiate(afterSelectedRowPrefab, selectedContent);
            spawnedAfterSelectedRows.Add(after);
        }
    }
}

    private string BuildExMultiline(List<string> exList)
    {
        if (exList == null || exList.Count == 0) return "";
        return string.Join("\n", exList.Where(s => !string.IsNullOrWhiteSpace(s)));
    }

    private void OnSendClicked()
{
    string cls = GetDropdownText(sendClassDropdown);
    if (string.IsNullOrWhiteSpace(cls) || cls.Equals("Выберите класс", StringComparison.OrdinalIgnoreCase))
    {
        Debug.LogError("Не выбран класс для отправки");
        return;
    }

    int teacherId = WebManagerTeacher.tData.teacherData.id;
    if (teacherId <= 0)
    {
        Debug.LogError("teacherID не задан/невалиден");
        return;
    }

    if (selectedIdtests.Count == 0)
    {
        Debug.LogWarning("Ничего не выбрано");
        return;
    }

    StopAllCoroutines();
    StartCoroutine(SendSelectedToServer(cls, teacherId));
}

   private IEnumerator SendSelectedToServer(string cls, int teacherId)
{
    WWWForm form = new WWWForm();
    form.AddField("type", "saveSelectedToCreateTest");
    form.AddField("teacherID", teacherId);
    form.AddField("class", cls);

    string idtestsJson = "[" + string.Join(",", selectedIdtests) + "]";
    form.AddField("idtests", idtestsJson);

    using var req = UnityWebRequest.Post(apiUrl, form);
    yield return req.SendWebRequest();

    if (req.result != UnityWebRequest.Result.Success)
    {
        Debug.LogError("SendSelected error: " + req.error);
        Debug.LogError(req.downloadHandler.text);
        yield break;
    }

    Debug.Log("SendSelected response: " + req.downloadHandler.text);

    selectedIdtests.Clear();
    SaveSelectedToPrefs();
    RedrawSelectedPanel();
}

    [Serializable] private class IntArrayWrapper { public int[] items; }

    private void SaveSelectedToPrefs()
    {
        string s = string.Join(",", selectedIdtests);
        PlayerPrefs.SetString(PrefKey, s);
        PlayerPrefs.Save();
    }

    private void LoadSelectedFromPrefs()
    {
        selectedIdtests.Clear();
        string s = PlayerPrefs.GetString(PrefKey, "");
        if (string.IsNullOrWhiteSpace(s)) return;

        foreach (var part in s.Split(','))
        {
            if (int.TryParse(part.Trim(), out int id) && id > 0)
                selectedIdtests.Add(id);
        }
    }
}