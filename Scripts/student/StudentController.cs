using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class StudentController : MonoBehaviour
{
    [Header("API")]
    [SerializeField] private string apiGetTestsUrl = "http://localhost/gotovTest.php";

    [Header("UI (List)")]
    [SerializeField] private TMP_Dropdown objectDropdown;
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject rowPrefab;
    [SerializeField] private GameObject objectPrefab;
    [SerializeField] private string allSubjectsLabel = "Все предметы";

    [Header("Panels")]
    [SerializeField] private GameObject panelList;
    [SerializeField] private GameObject panelStart;

    [Header("Start panel UI")]
    [SerializeField] private TMP_Text TMP_textOpisanie;
    [SerializeField] private TMP_Text TMP_textEX;
    [SerializeField] private TMP_Dropdown answersDropdown;
    [SerializeField] private Button answerButton;
    [SerializeField] private TMP_Text resultText;

    [SerializeField] private Transform exercisesContainer;
    [SerializeField] private GameObject exButtonPrefabNormal;
    [SerializeField] private GameObject exButtonPrefabGreen;
    [SerializeField] private GameObject exButtonPrefabRed;

    [Header("Result panel")]
    [SerializeField] private GameObject panelResult;
    [SerializeField] private TMP_Text resultSummaryText;
    [SerializeField] private Button finishButton;
    [SerializeField] private Button backToListButton;

    private Coroutine loadTestsCoroutine;

    private Dictionary<int, TestDto> testsById = new Dictionary<int, TestDto>();
    private TestDto currentTest;
    private int currentExIndex = -1;

    private int[] exStates;
    private GameObject[] exButtonGOs;

    private int correctCount = 0;
    private int answeredCount = 0;

    [Serializable]
    private class TestsResponse
    {
        public bool ok;
        public List<TestDto> tests;
        public string error;
    }

    [Serializable]
    private class TestDto
    {
        public int idtest;
        public string @object;
        public string opisanie;
        public int class_test;

        public List<ExerciseDto> exercises;
    }

    [Serializable]
    private class ExerciseDto
    {
        public string ex;
        public string trueAnswer;
        public string falseAnswer;
    }

    private void Start()
    {
        if (panelStart) panelStart.SetActive(false);
        if (panelList) panelList.SetActive(true);
        if (panelResult) panelResult.SetActive(false);

        if (objectDropdown)
        {
            objectDropdown.onValueChanged.RemoveListener(OnDropdownChanged);
            objectDropdown.onValueChanged.AddListener(OnDropdownChanged);
        }

        if (answerButton)
        {
            answerButton.onClick.RemoveAllListeners();
            answerButton.onClick.AddListener(OnAnswerClicked);
        }

        if (finishButton)
        {
            finishButton.onClick.RemoveAllListeners();
            finishButton.onClick.AddListener(OnFinishClicked);
        }

        if (backToListButton)
        {
            backToListButton.onClick.RemoveAllListeners();
            backToListButton.onClick.AddListener(BackToList);
        }

        ReloadTests();
    }

    private void OnDestroy()
    {
        if (objectDropdown)
            objectDropdown.onValueChanged.RemoveListener(OnDropdownChanged);
    }

    private void OnDropdownChanged(int _)
    {
        ReloadTests();
    }

    private void ReloadTests()
    {
        string selected = GetSelectedObject();

        if (loadTestsCoroutine != null)
        {
            StopCoroutine(loadTestsCoroutine);
            loadTestsCoroutine = null;
        }

        loadTestsCoroutine = StartCoroutine(LoadTests(selected));
    }

    private string GetSelectedObject()
    {
        if (!objectDropdown || objectDropdown.options == null || objectDropdown.options.Count == 0)
            return allSubjectsLabel;

        return objectDropdown.options[objectDropdown.value].text;
    }

    private IEnumerator LoadTests(string selectedObject)
    {
        ClearContent();

        var userData = WebManagerStudent.userData;
        string studentClassStr = GetStudentClassStringSafe(userData);
        int studentClassNumber = ExtractLeadingNumber(studentClassStr);
        bool hasValidStudentClassNumber = studentClassNumber > 0;

        string url = apiGetTestsUrl;
        if (!string.IsNullOrWhiteSpace(selectedObject) && selectedObject != allSubjectsLabel)
            url += "?object=" + UnityWebRequest.EscapeURL(selectedObject);

        using (var req = UnityWebRequest.Get(url))
        {
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"LoadTests failed: {req.error}");
                yield break;
            }

            var json = req.downloadHandler.text;
            var resp = JsonUtility.FromJson<TestsResponse>(json);

            if (resp == null)
            {
                Debug.LogError("LoadTests: response parse failed (resp == null)");
                yield break;
            }

            if (!resp.ok || resp.tests == null)
            {
                Debug.LogWarning($"LoadTests: ok={resp.ok}, error={resp.error}");
                yield break;
            }

            IEnumerable<TestDto> filtered = resp.tests;

            if (hasValidStudentClassNumber)
                filtered = filtered.Where(t => t.class_test == studentClassNumber);
            else
                filtered = Enumerable.Empty<TestDto>();

            var grouped = filtered
                .GroupBy(t => t.idtest)
                .Select(g =>
                {
                    var first = g.First();

                    var allExercises = g
                        .SelectMany(x => x.exercises ?? new List<ExerciseDto>())
                        .Where(e => e != null && !string.IsNullOrWhiteSpace(e.ex))
                        .ToList();

                    return new TestDto
                    {
                        idtest = first.idtest,
                        @object = first.@object,
                        opisanie = first.opisanie,
                        class_test = first.class_test,
                        exercises = allExercises
                    };
                })
                .OrderBy(t => t.idtest)
                .ToList();

            testsById = grouped.ToDictionary(x => x.idtest, x => x);

            foreach (var t in grouped)
            {
                var rowGo = Instantiate(rowPrefab, contentParent);
                var row = rowGo.GetComponent<GotovTestUI>();
                if (row == null)
                {
                    Debug.LogError("rowPrefab has no GotovTestUI component.");
                    continue;
                }

                string opisanie = t.opisanie ?? "";
                string exCombined = (t.exercises != null && t.exercises.Count > 0)
                    ? string.Join("\n", t.exercises.Select(e => e.ex))
                    : "";

                row.Bind(t.idtest, opisanie, exCombined, OnStartTestClicked);

                if (objectPrefab != null)
                    Instantiate(objectPrefab, contentParent);
            }

            var rt = contentParent as RectTransform;
            if (rt != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
        }
    }

    private void ClearContent()
    {
        if (!contentParent) return;

        for (int i = contentParent.childCount - 1; i >= 0; i--)
            Destroy(contentParent.GetChild(i).gameObject);
    }

    private void OnStartTestClicked(int idtest)
    {
        if (!testsById.TryGetValue(idtest, out var test) || test == null)
        {
            Debug.LogError("Test not found by idtest=" + idtest);
            return;
        }

        currentTest = test;

        correctCount = 0;
        answeredCount = 0;

        if (panelList) panelList.SetActive(false);
        if (panelResult) panelResult.SetActive(false);
        if (panelStart) panelStart.SetActive(true);

        if (resultText) resultText.text = "";
        if (TMP_textOpisanie) TMP_textOpisanie.text = currentTest.opisanie ?? "";

        BuildExercisesUI(currentTest);

        if (currentTest.exercises != null && currentTest.exercises.Count > 0)
            SelectExercise(0);
        else
            SelectExercise(-1);
    }

    private void ClearExercisesUI()
    {
        if (!exercisesContainer) return;

        for (int i = exercisesContainer.childCount - 1; i >= 0; i--)
            Destroy(exercisesContainer.GetChild(i).gameObject);
    }

    private void BuildExercisesUI(TestDto test)
    {
        ClearExercisesUI();

        int count = (test.exercises != null) ? test.exercises.Count : 0;
        exStates = new int[count];
        exButtonGOs = new GameObject[count];

        for (int i = 0; i < count; i++)
        {
            var go = Instantiate(exButtonPrefabNormal, exercisesContainer);
            exButtonGOs[i] = go;

            var ui = go.GetComponent<ExerciseNumberButtonUI>();
            if (ui != null) ui.Init(i, SelectExercise);
        }

        var rt = exercisesContainer as RectTransform;
        if (rt != null) LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
    }

    private void SelectExercise(int exIndex)
    {
        currentExIndex = exIndex;

        if (resultText) resultText.text = "";

        if (TMP_textEX)
        {
            if (currentTest == null || exIndex < 0 || currentTest.exercises == null || exIndex >= currentTest.exercises.Count)
                TMP_textEX.text = "";
            else
                TMP_textEX.text = currentTest.exercises[exIndex]?.ex ?? "";
        }

        RebuildAnswersDropdown();
    }

    private void RebuildAnswersDropdown()
    {
        if (!answersDropdown) return;

        answersDropdown.ClearOptions();

        if (currentTest == null || currentExIndex < 0 || currentTest.exercises == null || currentExIndex >= currentTest.exercises.Count)
        {
            answersDropdown.RefreshShownValue();
            return;
        }

        var ex = currentTest.exercises[currentExIndex];
        var options = new List<string>();

        options.AddRange(SplitAnswers(ex?.trueAnswer));
        options.AddRange(SplitAnswers(ex?.falseAnswer));

        options = options
            .Select(x => x?.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        answersDropdown.AddOptions(options);

        if (answersDropdown.options.Count > 0)
            answersDropdown.value = 0;

        answersDropdown.RefreshShownValue();
    }

    private void OnAnswerClicked()
    {
        if (currentTest == null) return;
        if (currentExIndex < 0 || currentTest.exercises == null || currentExIndex >= currentTest.exercises.Count) return;

        if (!answersDropdown || answersDropdown.options == null || answersDropdown.options.Count == 0) return;

        string selected = answersDropdown.options[answersDropdown.value].text?.Trim() ?? "";

        var ex = currentTest.exercises[currentExIndex];
        var trueList = SplitAnswers(ex?.trueAnswer);

        bool isCorrect = trueList.Any(a =>
            string.Equals(a?.Trim(), selected, StringComparison.OrdinalIgnoreCase));

        int prevState = exStates[currentExIndex];

        if (prevState != 0)
        {
            answeredCount -= 1;
            if (prevState == 1) correctCount -= 1;
        }

        if (isCorrect)
        {
            if (resultText) resultText.text = "Правильно";
            exStates[currentExIndex] = 1;
            correctCount += 1;
        }
        else
        {
            string correct = SplitAnswers(ex?.trueAnswer).FirstOrDefault() ?? "";
            if (resultText)
                resultText.text = !string.IsNullOrWhiteSpace(correct)
                    ? "Неправильно\nПравильный ответ: " + correct
                    : "Неправильно";

            exStates[currentExIndex] = -1;
        }

        answeredCount += 1;

        SetExerciseState(currentExIndex, exStates[currentExIndex]);
    }

    private void SetExerciseState(int index, int state)
    {
        if (index < 0 || exButtonGOs == null || index >= exButtonGOs.Length)
            return;

        GameObject prefab = exButtonPrefabNormal;
        if (state == 1) prefab = exButtonPrefabGreen;
        else if (state == -1) prefab = exButtonPrefabRed;

        var oldGo = exButtonGOs[index];
        int siblingIndex = oldGo.transform.GetSiblingIndex();
        Destroy(oldGo);

        var newGo = Instantiate(prefab, exercisesContainer);
        newGo.transform.SetSiblingIndex(siblingIndex);

        exButtonGOs[index] = newGo;

        var ui = newGo.GetComponent<ExerciseNumberButtonUI>();
        if (ui != null) ui.Init(index, SelectExercise);

        var rt = exercisesContainer as RectTransform;
        if (rt != null) LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
    }

    private void OnFinishClicked()
    {
        if (currentTest == null)
            return;

        int total = currentTest.exercises != null ? currentTest.exercises.Count : 0;
        int correct = correctCount;

        if (panelStart) panelStart.SetActive(false);
        if (panelResult) panelResult.SetActive(true);

        if (resultSummaryText)
            resultSummaryText.text = $"Результат: {correct} из {total}";
    }

    private void BackToList()
    {
        currentTest = null;
        currentExIndex = -1;
        correctCount = 0;
        answeredCount = 0;

        if (panelResult) panelResult.SetActive(false);
        if (panelStart) panelStart.SetActive(false);
        if (panelList) panelList.SetActive(true);

        ReloadTests();
    }

    private static List<string> SplitAnswers(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return new List<string>();

        return s.Replace("\r\n", "\n")
            .Replace("\r", "\n")
            .Split('\n')
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();
    }

    private string GetStudentClassStringSafe(UserData userData)
    {
        return userData?.playerData?.classroom;
    }

    private int ExtractLeadingNumber(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return 0;

        int value = 0;
        bool hasDigit = false;

        foreach (char c in s)
        {
            if (char.IsDigit(c))
            {
                hasDigit = true;
                value = value * 10 + (c - '0');
            }
            else if (hasDigit)
            {
                break;
            }
        }

        return hasDigit ? value : 0;
    }
}