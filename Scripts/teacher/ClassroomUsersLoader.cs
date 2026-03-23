using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.UI;
public class ClassroomUsersLoader : MonoBehaviour
{
    public string apiUrl = "http://localhost/teacher_get_students.php"; 
[Header("Для отображения баллов (rating.point)")]

public Transform contentParentForPoints;
public GameObject pointPrefab;
[Header("Для отображения ФИО(user.login)")]
public Transform contentParentForLogins;
public GameObject loginPrefab;
[Header("Для отображения данных (rating.data)")]
public Transform contentParentForData;
public GameObject dataPrefab;
[Header("Контейнер-колонка для Points и Data")]
public GameObject columnPrefab;
public int teacherId = 1;
void Start()
{
    StartCoroutine(LoadStudents());
}
IEnumerator LoadStudents()
{
    WWWForm form = new WWWForm();
    form.AddField("type", "get_students");
    form.AddField("teacher_id", teacherId.ToString());
using (UnityWebRequest www = UnityWebRequest.Post(apiUrl, form))
{
    yield return www.SendWebRequest();

    if (www.result != UnityWebRequest.Result.Success)
    {
        Debug.LogError("Request error: " + www.error);
        yield break;
    }

    string json = www.downloadHandler.text;
    Wrapper parsed = JsonUtility.FromJson<Wrapper>(json);

    if (contentParentForPoints != null)
    {
        foreach (Transform t in contentParentForPoints) Destroy(t.gameObject);
    }
    if (contentParentForLogins != null)
    {
        foreach (Transform t in contentParentForLogins) Destroy(t.gameObject);
    }
    if (contentParentForData != null)
    {
        foreach (Transform t in contentParentForData) Destroy(t.gameObject);
    }

    if (parsed == null || parsed.users == null || parsed.users.Length == 0)
    {
        Debug.Log("No students found or parse error. Response: " + json);
        yield break;
    }

    Dictionary<string, List<StudentData>> groupedStudents = new Dictionary<string, List<StudentData>>();
foreach (StudentData student in parsed.users)
{
    if (!groupedStudents.ContainsKey(student.login))
        groupedStudents[student.login] = new List<StudentData>();
    groupedStudents[student.login].Add(student);
}

foreach (var kvp in groupedStudents)
{
    string login = kvp.Key;
    List<StudentData> entries = kvp.Value;

    if (loginPrefab != null && contentParentForLogins != null)
    {
        GameObject loginGo = Instantiate(loginPrefab, contentParentForLogins);
        SetTextOnPrefab(loginGo, login);
    }

    Transform dataColumn = null;
    if (columnPrefab != null && contentParentForData != null)
    {
        GameObject col = Instantiate(columnPrefab, contentParentForData);
        dataColumn = col.transform;
    }

    Transform pointsColumn = null;
    if (columnPrefab != null && contentParentForPoints != null)
    {
        GameObject col = Instantiate(columnPrefab, contentParentForPoints);
        pointsColumn = col.transform;
    }

    foreach (var s in entries)
    {
        if (dataColumn != null && dataPrefab != null)
        {
            GameObject dataGo = Instantiate(dataPrefab, dataColumn);
            SetTextOnPrefab(dataGo, s.rating_data);
        }
        if (pointsColumn != null && pointPrefab != null)
        {
            GameObject pointGo = Instantiate(pointPrefab, pointsColumn);
            SetTextOnPrefab(pointGo, s.point.ToString());
        }
    }
}}

}
void SetTextOnPrefab(GameObject prefabInstance, string text)
{
    TextMeshProUGUI tmp = prefabInstance.GetComponentInChildren<TextMeshProUGUI>();
    if (tmp != null)
    {
        tmp.text = text;
        return;
    }
    Text txt = prefabInstance.GetComponentInChildren<Text>();
    if (txt != null)
    {
        txt.text = text;
        return;
    }
    Debug.LogWarning("В префабе '" + prefabInstance.name + "' не найден компонент Text или TextMeshProUGUI.");
}
[System.Serializable]
public class Wrapper
{
    public string status;
    public string message;
    public StudentData[] users;
}
[System.Serializable]
public class StudentData
{
    public string login;
    public int point;
    public string rating_data;
}
}