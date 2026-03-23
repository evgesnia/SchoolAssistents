using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class ClassDropdownFromDB : MonoBehaviour
{
    [Header("Ссылка на PHP-скрипт")]
    [SerializeField] private string phpUrl = "http://localhost/get_classes.php";
    [Header("Dropdown")]
    [SerializeField] private TMP_Dropdown classesDropdown;
    private int teacherID;

    [System.Serializable]
    private class ObjectsResponse
    {
        public bool success;
        public List<string> objects;   
        public List<string> classes;
        public List<int> classIds;     
        public string error;
    }

    private void Start()
    {
        if (classesDropdown == null)
        {
            Debug.LogError("ObjectsDropdownLoader: не назначен TMP_Dropdown в инспекторе");
            return;
        }

        if (WebManagerTeacher.tData == null || WebManagerTeacher.tData.teacherData == null)
        {
            Debug.LogError("Нет данных авторизованного учителя (WebManagerTeacher.tData.teacherData == null)");
            return;
        }

        teacherID = WebManagerTeacher.tData.teacherData.id;
        StartCoroutine(LoadObjectsForTeacher(teacherID));
    }

    private IEnumerator LoadObjectsForTeacher(int tId)
    {
        string url = phpUrl + "?teacher_id=" + UnityWebRequest.EscapeURL(tId.ToString());

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            if (request.result != UnityWebRequest.Result.Success)
#else
            if (request.isNetworkError || request.isHttpError)
#endif
            {
                Debug.LogError("Ошибка запроса: " + request.error);
                yield break;
            }

            string json = request.downloadHandler.text;
            ObjectsResponse response = JsonUtility.FromJson<ObjectsResponse>(json);

            if (response == null || !response.success)
            {
                Debug.LogError("Ошибка в ответе сервера: " + (response != null ? response.error : "response == null"));
                Debug.LogError("JSON: " + json);
                yield break;
            }

            FillDropdown(response.classes, "Выберите класс");
            Debug.Log("ClassIds учителя: " + string.Join(",", response.classIds));

            Debug.Log("ClassIds учителя: " + string.Join(",", response.classIds));
        }
    }

    private void FillDropdown(List<string> items, string placeholder)
{
    classesDropdown.ClearOptions();
    var options = new List<TMP_Dropdown.OptionData>
    {
        new TMP_Dropdown.OptionData(placeholder)
    };
    if (items != null)
    {
        foreach (var s in items)
        {
            if (string.IsNullOrWhiteSpace(s)) continue;
            options.Add(new TMP_Dropdown.OptionData(s.Trim()));
        }
    }
    classesDropdown.AddOptions(options);
    classesDropdown.value = 0;
    classesDropdown.RefreshShownValue();
}
}