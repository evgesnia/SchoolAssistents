using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class TaskItem
{
    public int id_createtest;
    public string ex;
    public string answer;
    public int type;
    public string trueAnswer;
    public string falseAnswer;
}

[System.Serializable]
public class TestResponse
{
    public string status;
    public string opisanie;
    public int type;
    public List<TaskItem> tasks;
}

public class TestManager : MonoBehaviour
{
    [Header("UI ссылки")]
    [SerializeField] private TMP_Text TMP_TextOpisanie;
    [SerializeField] private TMP_Text TMP_TextEx;
    [SerializeField] private TMP_InputField answerInput;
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

    private List<TaskItem> tasks = new List<TaskItem>();
    private int currentTaskIndex = 0;
    private int currentCreateTestId = 0;

    public void SetUserId(int userId)
    {
        currentUserId = userId;
    }
private int currentTeacherId;

public void StartTestById(int idtest, int idTeacher)
{
    currentTestId = idtest;
    currentTeacherId = idTeacher;

    Debug.Log($"TestManager: старт теста. idtest={currentTestId}, idTeacher={currentTeacherId}, userID={currentUserId}");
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

    IEnumerator LoadTestFromServer()
    {
        if (saveStatusText != null)
            saveStatusText.text = "";

        WWWForm form = new WWWForm();
        form.AddField("idtest", currentTestId);
        form.AddField("id_user", currentUserId);
        form.AddField("idTeacher", currentTeacherId);

        using (UnityWebRequest www = UnityWebRequest.Post(getTestUrl, form))
        {
#if UNITY_2020_1_OR_NEWER
            yield return www.SendWebRequest();
#else
            yield return www.Send();
#endif

#if UNITY_2020_1_OR_NEWER
            if (www.result == UnityWebRequest.Result.ConnectionError ||
                www.result == UnityWebRequest.Result.ProtocolError)
#else
            if (www.isNetworkError || www.isHttpError)
#endif
            {
                Debug.LogError("Ошибка загрузки теста: " + www.error);
                yield break;
            }

            string resp = www.downloadHandler.text;
            Debug.Log("Ответ get_test_data.php: " + resp);

            TestResponse data;
            try
            {
                data = JsonUtility.FromJson<TestResponse>(resp);
            }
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

    void CreateTaskButtons()
    {
        for (int i = buttonsParent.childCount - 1; i >= 0; i--)
        {
            Destroy(buttonsParent.GetChild(i).gameObject);
        }

        for (int i = 0; i < tasks.Count; i++)
        {
            int index = i;
            Button btn = Instantiate(buttonPrefab, buttonsParent);

            btn.onClick.AddListener(() => OnTaskButtonClick(index));

            TMP_Text btnText = btn.GetComponentInChildren<TMP_Text>();
            if (btnText != null)
            {
                btnText.text = (index + 1).ToString();
            }
        }
    }

    void OnTaskButtonClick(int index)
    {
        ShowTask(index);
    }

    void ShowTask(int index)
    {
        if (index < 0 || index >= tasks.Count) return;
        currentTaskIndex = index;

        TaskItem t = tasks[currentTaskIndex];
        currentCreateTestId = t.id_createtest;

        if (TMP_TextEx != null)
            TMP_TextEx.text = t.ex;

        if (answerInput != null)
            answerInput.text = t.answer ?? "";

        if (saveStatusText != null)
            saveStatusText.text = "";
    }

    IEnumerator SaveCurrentAnswer()
    {
        if (tasks == null || tasks.Count == 0) yield break;

        TaskItem t = tasks[currentTaskIndex];
        string answer = answerInput != null ? answerInput.text : "";

        WWWForm form = new WWWForm();
        form.AddField("id_user", currentUserId);
        form.AddField("id_createtest", t.id_createtest);
        form.AddField("idTeacher", currentTeacherId);
        form.AddField("answer", answer);
        using (UnityWebRequest www = UnityWebRequest.Post(saveAnswerUrl, form))
        {
#if UNITY_2020_1_OR_NEWER
            yield return www.SendWebRequest();
#else
            yield return www.Send();
#endif

#if UNITY_2020_1_OR_NEWER
            if (www.result == UnityWebRequest.Result.ConnectionError ||
                www.result == UnityWebRequest.Result.ProtocolError)
#else
            if (www.isNetworkError || www.isHttpError)
#endif
            {
                Debug.LogError("Ошибка сохранения ответа: " + www.error);

                if (saveStatusText != null)
                    saveStatusText.text = "Ошибка сохранения";

                yield break;
            }

            string resp = www.downloadHandler.text;   // <= тут тоже без `
            Debug.Log("Ответ save_answer.php: " + resp);

            tasks[currentTaskIndex].answer = answer;

            if (saveStatusText != null)
                saveStatusText.text = "Сохранено";
        }
    }

    IEnumerator FinishTestOnServer()
{
    WWWForm form = new WWWForm();
    form.AddField("idtest", currentTestId);
    form.AddField("id_user", currentUserId);
    form.AddField("idTeacher", currentTeacherId);

    Debug.Log($"[FinishTestOnServer] SEND: idtest={currentTestId}, idTeacher={currentTeacherId}, id_user={currentUserId}");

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

        string resp = www.downloadHandler.text;
        Debug.Log("Ответ finish_test.php: " + resp);

        resp = resp.Trim();

        bool success = false;

        if (finishText != null)
        {
            if (resp == "ok")
            {
                finishText.text = "Тест завершён";
                success = true;
            }
            else if (resp == "not_full")
            {
                finishText.text = "Тест пройден не полностью";
                success = true;
            }
            else
            {
                finishText.text = "Ошибка завершения";
            }
        }

        if (success)
        {
            if (testsLoader != null)
            {
                testsLoader.LoadTestForCurrentUser();
            }
        }
    }
}}