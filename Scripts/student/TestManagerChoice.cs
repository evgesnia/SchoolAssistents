using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;

public class TestManagerChoice : MonoBehaviour
{
    [Header("UI ссылки")]
    [SerializeField] private TMP_Text TMP_TextOpisanie;
    [SerializeField] private TMP_Text TMP_TextEx;
    [SerializeField] private TMP_Dropdown answerDropdown;

    [SerializeField] private Transform buttonsParent;
    [SerializeField] private Button buttonPrefab;

    [SerializeField] private TMP_Text saveStatusText;
    [SerializeField] private TMP_Text finishText;

    [SerializeField] private TestsLoader testsLoader;

    [Header("PHP URLs")]
    [SerializeField] private string getTestUrl = "http://localhost/get_test_data.php";
    [SerializeField] private string saveAnswerUrl = "http://localhost/save_answer.php";
    [SerializeField] private string finishTestUrl = "http://localhost/finish_test.php";

    private int currentUserId;
    private int currentTestId;
    private int currentTeacherId;

    private List<TaskItem> tasks = new List<TaskItem>();
    private int currentTaskIndex = 0;

    public void SetUserId(int userId) => currentUserId = userId;

    public void StartTestById(int idtest, int idTeacher)
    {
        currentTestId = idtest;
        currentTeacherId = idTeacher;
        StartCoroutine(LoadTestFromServer());
    }

    public void OnSaveAnswerButton()
    {
        if (tasks == null || tasks.Count == 0) return;
        StartCoroutine(SaveCurrentAnswer());
    }

    public void OnFinishTestButton()
    {
        StartCoroutine(FinishTestOnServer());
    }

    private IEnumerator LoadTestFromServer()
    {
        if (saveStatusText != null) saveStatusText.text = "";

        WWWForm form = new WWWForm();
        form.AddField("idtest", currentTestId);
        form.AddField("id_user", currentUserId);
        form.AddField("idTeacher", currentTeacherId);

        using (UnityWebRequest www = UnityWebRequest.Post(getTestUrl, form))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.ConnectionError ||
                www.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Ошибка загрузки теста: " + www.error);
                yield break;
            }

            string resp = www.downloadHandler.text;
            Debug.Log("Ответ get_test_data.php: " + resp);

            TestResponse data;
            try { data = JsonUtility.FromJson<TestResponse>(resp); }
            catch
            {
                Debug.LogError("Не удалось распарсить JSON get_test_data.php");
                yield break;
            }

            if (data == null || data.status != "ok" || data.tasks == null || data.tasks.Count == 0)
            {
                Debug.LogWarning("Тест не найден или нет задач");
                yield break;
            }

            tasks = data.tasks;
            currentTaskIndex = 0;

            if (TMP_TextOpisanie != null)
                TMP_TextOpisanie.text = data.opisanie;

            CreateTaskButtons();
            ShowTask(0);
        }
    }

    private void CreateTaskButtons()
    {
        for (int i = buttonsParent.childCount - 1; i >= 0; i--)
            Destroy(buttonsParent.GetChild(i).gameObject);

        for (int i = 0; i < tasks.Count; i++)
        {
            int index = i;
            Button btn = Instantiate(buttonPrefab, buttonsParent);
            btn.onClick.AddListener(() => ShowTask(index));

            TMP_Text btnText = btn.GetComponentInChildren<TMP_Text>();
            if (btnText != null) btnText.text = (index + 1).ToString();
        }
    }

    private void ShowTask(int index)
    {
        if (index < 0 || index >= tasks.Count) return;

        currentTaskIndex = index;
        TaskItem t = tasks[currentTaskIndex];

        if (TMP_TextEx != null)
            TMP_TextEx.text = t.ex;

        if (answerDropdown != null)
        {
            answerDropdown.ClearOptions();

            var opts = new List<string>();

if (!string.IsNullOrWhiteSpace(t.trueAnswer))
    opts.Add(t.trueAnswer.Trim());


if (!string.IsNullOrWhiteSpace(t.falseAnswer))
{

    var lines = t.falseAnswer
        .Replace("\r\n", "\n")
        .Replace("\r", "\n")
        .Split('\n');

    foreach (var line in lines)
    {
        var s = line.Trim();
        if (!string.IsNullOrEmpty(s))
            opts.Add(s);
    }
}

            if (opts.Count == 0)
            {
                opts.Add("True");
                opts.Add("False");
            }

            answerDropdown.AddOptions(opts);

            int selected = 0;
            if (!string.IsNullOrEmpty(t.answer))
            {
                int found = opts.IndexOf(t.answer);
                if (found >= 0) selected = found;
            }
            answerDropdown.value = selected;
            answerDropdown.RefreshShownValue();
        }

        if (saveStatusText != null)
            saveStatusText.text = "";
    }

    private IEnumerator SaveCurrentAnswer()
    {
        TaskItem t = tasks[currentTaskIndex];

        string answer = "";
        if (answerDropdown != null && answerDropdown.options.Count > 0)
            answer = answerDropdown.options[answerDropdown.value].text;

        WWWForm form = new WWWForm();
        form.AddField("id_user", currentUserId);
        form.AddField("id_createtest", t.id_createtest);
        form.AddField("idTeacher", currentTeacherId);
        form.AddField("answer", answer);

        using (UnityWebRequest www = UnityWebRequest.Post(saveAnswerUrl, form))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.ConnectionError ||
                www.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Ошибка сохранения ответа: " + www.error);
                if (saveStatusText != null) saveStatusText.text = "Ошибка сохранения";
                yield break;
            }

            string resp = www.downloadHandler.text;
            Debug.Log("Ответ save_answer.php: " + resp);

            tasks[currentTaskIndex].answer = answer;
            if (saveStatusText != null) saveStatusText.text = "Сохранено";
        }
    }

    private IEnumerator FinishTestOnServer()
    {
        WWWForm form = new WWWForm();
        form.AddField("idtest", currentTestId);
        form.AddField("id_user", currentUserId);
        form.AddField("idTeacher", currentTeacherId);

        using (UnityWebRequest www = UnityWebRequest.Post(finishTestUrl, form))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.ConnectionError ||
                www.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Ошибка завершения теста: " + www.error);
                if (finishText != null) finishText.text = "Ошибка завершения";
                yield break;
            }

            string resp = www.downloadHandler.text.Trim();
            Debug.Log("Ответ finish_test.php: " + resp);

            bool success = (resp == "ok" || resp == "not_full");
            if (finishText != null)
            {
                if (resp == "ok") finishText.text = "Тест завершён";
                else if (resp == "not_full") finishText.text = "Тест пройден не полностью";
                else finishText.text = "Ошибка завершения";
            }

            if (success && testsLoader != null)
                testsLoader.LoadTestForCurrentUser();
        }
    }
}