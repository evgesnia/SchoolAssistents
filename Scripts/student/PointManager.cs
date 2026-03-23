using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

[System.Serializable]
public class PointResult
{
    public int idtest;
    public int total;
    public int correct;
    public float percent;
    public int point;
    public string date;
    public string @object;
}

[System.Serializable]
public class PointsResponse
{
    public bool success;
    public string message;
    public string error;
    public PointResult[] results;
}

public class PointManager : MonoBehaviour
{
    [Header("Настройки PHP")]
    [SerializeField] private string phpUrl = "http://localhost/point.php";

    private int currentUserId;

    [Header("UI (необязательно)")]
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private TestsLoader testsLoader;

    public void SetUserId(int userId)
    {
        currentUserId = userId;
    }

    public void StartTestById(int idtest, int idTeacher){}

    public void CalculatePoints()
    {
        Debug.Log($"CalculatePoints: currentUserId={currentUserId}");

        if (currentUserId <= 0)
        {
            Debug.LogError("Не задан id пользователя");
            ShowError("Не задан ID пользователя");
            return;
        }

        StartCoroutine(SendPointsRequest());
    }

    private IEnumerator SendPointsRequest()
    {
        WWWForm form = new WWWForm();

        form.AddField("userID", currentUserId);

        Debug.Log("Отправляю запрос POST на: " + phpUrl + " с userID=" + currentUserId);

        using (UnityWebRequest www = UnityWebRequest.Post(phpUrl, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                string errorMsg = $"HTTP {www.responseCode}: {www.error}";
                Debug.LogError("Ошибка запроса: " + errorMsg);
                ShowError(errorMsg);
                yield break;
            }

            string responseText = www.downloadHandler.text;
            Debug.Log("Ответ от PHP:\n" + responseText);

            try
            {
                PointsResponse response = JsonUtility.FromJson<PointsResponse>(responseText);

                if (response != null && response.success && response.results != null)
                {
                    var lines = new System.Text.StringBuilder();
                    lines.AppendLine("Оценки рассчитаны:");
                    foreach (var r in response.results)
                    {
                        lines.AppendLine(
                            $"Тест: {r.idtest} | Всего: {r.total} | Верно: {r.correct} | {r.percent}% | Оценка: {r.point}"
                        );
                    }

                    ShowResult(lines.ToString());
                }
                else
                {
                    string err = (response != null && !string.IsNullOrEmpty(response.error))
                        ? response.error
                        : "Неизвестная ошибка или пустой ответ";
                    ShowError($"Ошибка PHP: {err}");
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Ошибка парсинга JSON: {ex}\nОтвет: {responseText}");
                ShowError($"Ошибка парсинга ответа:\n{ex.Message}");
            }
        }
    }

    private void ShowResult(string text)
    {
        if (resultText != null)
            resultText.text = text;
    }

    private void ShowError(string text)
    {
        if (resultText != null)
            resultText.text = $"<color=red>{text}</color>";
    }
}