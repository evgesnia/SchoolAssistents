using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class test : MonoBehaviour
{
    [Header("URL до PHP-скриптов ")]
    [SerializeField] private string testPhpUrl = "http://localhost/test.php";
    [SerializeField] private string getTestPhpUrl = "http://localhost/getTest.php";

    [Header("Текстовые поля для ответов (name из exercise)")]
    [SerializeField] private TextMeshProUGUI[] nameTexts; // по 4 на каждый test.opisanie

    [Header("Текстовые поля для opisanie из таблицы test")]
    [SerializeField] private TextMeshProUGUI[] descriptionTexts;

    [Header("Кнопки 'Выбрать' для каждого варианта")]
    [SerializeField] private Button[] selectButtons;  // по 4 на каждый тест

    [Header("ПРЕФАБ строки выбранного упражнения (текст + кнопка удалить)")]
    [SerializeField] private SelectedExerciseRowUI selectedExerciseRowPrefab;

    [Header("Родитель для созданных текстов выбранных упражнений")]
    [SerializeField] private Transform selectedExercisesParent;

    private List<SelectedExerciseRowUI> selectedExerciseRows = new List<SelectedExerciseRowUI>();
    private List<ExerciseItem> selectedExercises = new List<ExerciseItem>();

    private List<TestItem> loadedTests;
    private string teacherObjects = "";

    private int teacherID = 0;

    [Header("НОВЫЙ Dropdown выбора класса (TMP)")]
    [SerializeField] private TMP_Dropdown newClassDropdown;
    [Header("Dropdown выбора класса (TMP)")]
    [SerializeField] private TMP_Dropdown classDropdown;

    [Header("UI")]
[SerializeField] private GameObject selectPanelPrefab;
[SerializeField] private Transform selectPanelParent;
[SerializeField] private float panelShowTime = 3f;

private Coroutine panelRoutine;
private GameObject selectPanelInstance;

    private string selectedClass = "";


    [Serializable]
    public class ExerciseItem
    {
        public int id;
        public int test_id;
        public string name;
    }

    [Serializable]
    public class TestItem
    {
        public int id;
        public string @class;
        public string opisanie;
        public int number;
        public string @object;

        public List<ExerciseItem> exercises;
    }

    [Serializable]
    public class TestResponse
    {
        public bool isError;
        public string errorText;
        public List<TestItem> tests;
    }

    private void Start()
    {
        if (WebManagerTeacher.tData == null ||
            WebManagerTeacher.tData.teacherData == null ||
            string.IsNullOrEmpty(WebManagerTeacher.tData.teacherData.objects))
        {
            Debug.LogError("test.cs: нет данных об учителе или objects пустой. Убедись, что авторизация прошла и tData заполнен.");
            return;
        }

        teacherObjects = WebManagerTeacher.tData.teacherData.objects;
        teacherID      = WebManagerTeacher.tData.teacherData.id;

        Debug.Log("test.cs: teacherObjects = " + teacherObjects);
        Debug.Log("test.cs: teacherID = " + teacherID);

        if (classDropdown == null)
        {
            Debug.LogError("Не назначен classDropdown в инспекторе.");
            return;
        }

        classDropdown.onValueChanged.RemoveAllListeners();
        classDropdown.onValueChanged.AddListener(OnClassDropdownChanged);

        OnClassDropdownChanged(classDropdown.value);
        StartCoroutine(LoadTests());
    }
    
    [SerializeField] private string classPlaceholderText = "Выберите класс";

private bool TryUpdateSelectedClassFromDropdown()
{
    TMP_Dropdown dd = newClassDropdown != null ? newClassDropdown : classDropdown;

    if (dd == null || dd.options == null || dd.options.Count == 0)
    {
        selectedClass = "";
        Debug.LogError("Dropdown класса не назначен или пуст.");
        return false;
    }

    int index = Mathf.Clamp(dd.value, 0, dd.options.Count - 1);
    selectedClass = dd.options[index].text?.Trim() ?? "";

    if (string.IsNullOrWhiteSpace(selectedClass) ||
        selectedClass.Equals(classPlaceholderText, StringComparison.OrdinalIgnoreCase))
    {
        Debug.LogError("Выбери класс (нельзя оставлять 'Выберите класс').");
        return false;
    }

    return true;
}
    
    private void ShowSelectPanelForSeconds()
{
    if (selectPanelPrefab == null)
    {
        Debug.LogWarning("selectPanelPrefab не назначен в инспекторе.");
        return;
    }

    if (panelRoutine != null)
        StopCoroutine(panelRoutine);

    if (selectPanelInstance != null)
        Destroy(selectPanelInstance);

    panelRoutine = StartCoroutine(ShowPanelRoutine());
}
    private IEnumerator ShowPanelRoutine()
{

    if (selectPanelParent != null)
        selectPanelInstance = Instantiate(selectPanelPrefab, selectPanelParent);
    else
        selectPanelInstance = Instantiate(selectPanelPrefab);

    var rt = selectPanelInstance.GetComponent<RectTransform>();
    if (rt != null) rt.SetAsLastSibling();

    yield return new WaitForSeconds(panelShowTime);

    if (selectPanelInstance != null)
        Destroy(selectPanelInstance);

    selectPanelInstance = null;
    panelRoutine = null;
}

    private IEnumerator LoadTests()
{
    if (string.IsNullOrEmpty(teacherObjects))
    {
        Debug.LogError("teacherObjects не задан.");
        yield break;
    }

    if (!TryUpdateSelectedClassFromDropdown())
        yield break;

    WWWForm form = new WWWForm();
    form.AddField("type", "getTests");
    form.AddField("objects", teacherObjects);
    form.AddField("class",GetSelectedClass());

    using (UnityWebRequest www = UnityWebRequest.Post(testPhpUrl, form))
    {
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Ошибка сети при запросе test.php: " + www.error);
            Debug.LogError("Ответ сервера: " + www.downloadHandler.text);
            yield break;
        }

        string json = www.downloadHandler.text;
        Debug.Log("Ответ test.php: " + json);

        TestResponse response;
        try { response = JsonUtility.FromJson<TestResponse>(json); }
        catch (Exception e)
        {
            Debug.LogError("Ошибка парсинга JSON: " + e);
            yield break;
        }

        if (response == null || response.isError)
        {
            Debug.LogError("Сервер вернул ошибку: " + (response != null ? response.errorText : "response == null"));
            yield break;
        }

        loadedTests = response.tests ?? new List<TestItem>();
        ApplyToTextMeshPro(loadedTests);
    }
}

    private void ApplyToTextMeshPro(List<TestItem> tests)
    {

        for (int i = 0; i < nameTexts.Length; i++)
        {
            if (nameTexts[i] != null)
                nameTexts[i].text = "";
        }
        for (int i = 0; i < descriptionTexts.Length; i++)
        {
            if (descriptionTexts[i] != null)
                descriptionTexts[i].text = "";
        }

        foreach (var row in selectedExerciseRows)
        {
            if (row != null)
            Destroy(row.gameObject);
        }
        selectedExerciseRows.Clear();
        selectedExercises.Clear();

        int testCount = Mathf.Min(tests.Count, descriptionTexts.Length);

        if (selectButtons.Length != nameTexts.Length)
        {
            Debug.LogWarning("selectButtons.Length должен совпадать с nameTexts.Length");
        }

        for (int i = 0; i < testCount; i++)
        {
            TestItem t = tests[i];

            if (descriptionTexts[i] != null)
                descriptionTexts[i].text = t.opisanie;

            int baseIndex = i * 4;

            if (t.exercises != null)
            {
                int exCount = Mathf.Min(4, t.exercises.Count);

                for (int j = 0; j < exCount; j++)
                {
                    int idx = baseIndex + j;
                    if (idx >= nameTexts.Length)
                        break;

                    if (nameTexts[idx] != null)
                        nameTexts[idx].text = t.exercises[j].name;

                    if (idx < selectButtons.Length && selectButtons[idx] != null)
                    {
                        int testIndex = i;
                        int exIndex = j;

                        selectButtons[idx].onClick.RemoveAllListeners();
                        selectButtons[idx].onClick.AddListener(
                            () => OnSelectExercise(testIndex, exIndex)
                        );
                    }
                }
            }
        }
    }

    private void OnSelectExercise(int testIndex, int exerciseIndex)
    {
        ShowSelectPanelForSeconds();
        if (loadedTests == null) return;
        if (testIndex < 0 || testIndex >= loadedTests.Count) return;

        var testItem = loadedTests[testIndex];
        if (testItem.exercises == null) return;
        if (exerciseIndex < 0 || exerciseIndex >= testItem.exercises.Count) return;

        ExerciseItem ex = testItem.exercises[exerciseIndex];

        selectedExercises.Add(ex);

        if (selectedExerciseRowPrefab != null && selectedExercisesParent != null)
        {
            var row = Instantiate(selectedExerciseRowPrefab, selectedExercisesParent);

            ExerciseItem exLocal = ex;
            SelectedExerciseRowUI rowLocal = row;

            row.Init(exLocal.name, () =>
            {
                int idx = selectedExercises.FindIndex(x => x.id == exLocal.id);
                if (idx >= 0) selectedExercises.RemoveAt(idx);

                selectedExerciseRows.Remove(rowLocal);
                if (rowLocal != null) Destroy(rowLocal.gameObject);
            });

            selectedExerciseRows.Add(row);
        }
        else
        {
            Debug.LogWarning("Не назначен selectedExerciseRowPrefab или selectedExercisesParent");
        }

        Debug.Log($"Выбран тест {testIndex}, упражнение {exerciseIndex}: {ex.name}");
    }

    [Serializable]
    public class IdTestResponse
    {
        public bool isError;
        public string errorText;
        public int idtest;
    }

    public void OnSendButton()
{
    if (selectedExercises.Count == 0)
    {
        Debug.LogWarning("Ничего не выбрано для отправки");
        return;
    }

    if (!TryUpdateSelectedClassFromDropdown())
        return;

    StartCoroutine(SendAllSelected());
}

    private IEnumerator SendAllSelected()
    {
        WWWForm form = new WWWForm();
        form.AddField("type", "getNextIdTest");
        form.AddField("teacherID", teacherID);

        int idtest;

        using (UnityWebRequest www = UnityWebRequest.Post(testPhpUrl, form))
        {
            yield return www.SendWebRequest();

#if UNITY_2020_2_OR_NEWER
            if (www.result != UnityWebRequest.Result.Success)
#else
            if (www.isNetworkError || www.isHttpError)
#endif
            {
                Debug.LogError("Ошибка сети при запросе getNextIdTest: " + www.error);
                yield break;
            }

            string json = www.downloadHandler.text;
            Debug.Log("Ответ getNextIdTest: " + json);

            IdTestResponse resp;
            try
            {
                resp = JsonUtility.FromJson<IdTestResponse>(json);
            }
            catch (Exception e)
            {
                Debug.LogError("Ошибка парсинга JSON (getNextIdTest): " + e);
                yield break;
            }

            if (resp == null || resp.isError)
            {
                Debug.LogError("getNextIdTest вернул ошибку: " + (resp != null ? resp.errorText : "resp == null"));
                yield break;
            }

            idtest = resp.idtest;
        }

        foreach (var ex in selectedExercises)
        {
            yield return StartCoroutine(SaveToCreateTest(ex.name, idtest));
        }

        Debug.Log($"Все выбранные упражнения отправлены и записаны в createtest c idtest = {idtest}");
        selectedExercises.Clear();
        yield return StartCoroutine(CallGetTestPhp());
    }

    private void OnClassDropdownChanged(int index)
{
    if (classDropdown == null || classDropdown.options == null || classDropdown.options.Count == 0)
    {
        selectedClass = "";
        return;
    }

    index = Mathf.Clamp(index, 0, classDropdown.options.Count - 1);
    selectedClass = classDropdown.options[index].text?.Trim() ?? "";

    Debug.Log("Выбран класс из dropdown: " + selectedClass);

    StopAllCoroutines();
    StartCoroutine(LoadTests());
    
} 
public string GetSelectedClass()
{
    if (classDropdown == null) return "";

    int idx = classDropdown.value;

    if (idx <= 0) return "";

    return classDropdown.options[idx].text.Trim();
}
    private IEnumerator SaveToCreateTest(string namePrefab, int idtest)
{
    if (string.IsNullOrWhiteSpace(selectedClass) || selectedClass == "Выберите класс")
    {
        Debug.LogError("Класс не выбран (или выбран плейсхолдер) — отправка отменена.");
        yield break;
    }

    WWWForm form = new WWWForm();
    form.AddField("type", "saveToCreateTest"); 
    form.AddField("teacherID", teacherID);
    form.AddField("class", selectedClass);
    form.AddField("idtest", idtest);
    form.AddField("namePrefab", namePrefab);

    using (UnityWebRequest www = UnityWebRequest.Post(testPhpUrl, form))
    {
        yield return www.SendWebRequest();

#if UNITY_2020_2_OR_NEWER
        if (www.result != UnityWebRequest.Result.Success)
#else
        if (www.isNetworkError || www.isHttpError)
#endif
        {
            Debug.LogError("Ошибка сети при запросе saveToCreateTest: " + www.error);
            Debug.LogError("Ответ сервера: " + www.downloadHandler.text);
            yield break;
        }

        string json = www.downloadHandler.text;
        Debug.Log("Ответ saveToCreateTest: " + json);

        TestResponse resp = null;
        try { resp = JsonUtility.FromJson<TestResponse>(json); }
        catch (Exception e)
        {
            Debug.LogError("Ошибка парсинга JSON (saveToCreateTest): " + e);
            yield break;
        }

        if (resp == null)
        {
            Debug.LogError("saveToCreateTest: resp == null");
            yield break;
        }

        if (resp.isError)
        {
            Debug.LogError("saveToCreateTest вернул ошибку: " + resp.errorText);
            yield break;
        }

        Debug.Log("Данные успешно записаны в createtest");
    }
}

    private IEnumerator CallGetTestPhp()
{
    using (UnityWebRequest www = UnityWebRequest.Get(getTestPhpUrl))
    {
        yield return www.SendWebRequest();

#if UNITY_2020_2_OR_NEWER
        if (www.result != UnityWebRequest.Result.Success)
#else
        if (www.isNetworkError || www.isHttpError)
#endif
        {
            Debug.LogError("Ошибка сети при запросе getTest.php: " + www.error);
            yield break;
        }

        Debug.Log("getTest.php отработал. Ответ: " + www.downloadHandler.text);
    }
}}