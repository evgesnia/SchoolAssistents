using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class StatysDropdownLoader : MonoBehaviour
{
    [Header("Ссылка на PHP-скрипт")]
    [SerializeField] private string phpUrl = "http://localhost/get_statys.php";

    [Header("Dropdown")]
    [SerializeField] private TMP_Dropdown objectsDropdown;

    [System.Serializable]
    private class ObjectsResponse
    {
        public bool success;
        public List<string> statysTest;
        public string error;
    }

    private void Start()
    {
        if (objectsDropdown == null)
        {
            Debug.LogError("StatysDropdownLoader: не назначен TMP_Dropdown в инспекторе");
            return;
        }

        StartCoroutine(LoadObjects());
    }

    private IEnumerator LoadObjects()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(phpUrl))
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
            Debug.Log("Ответ сервера: " + json);

            ObjectsResponse response = JsonUtility.FromJson<ObjectsResponse>(json);

            if (response == null)
            {
                Debug.LogError("Не удалось распарсить JSON (response == null)");
                yield break;
            }

            if (!response.success)
            {
                Debug.LogError("Ошибка в ответе сервера: " + response.error);
                yield break;
            }

            FillDropdown(response.statysTest);
        }
    }

    private void FillDropdown(List<string> statysTest)
{
    objectsDropdown.ClearOptions();

    List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>
    {
        new TMP_Dropdown.OptionData("Выберите статус")
    };

    foreach (var status in statysTest)
    {
        Debug.Log("Получен статус из JSON: '" + status + "'");

        if (string.IsNullOrEmpty(status)) 
            continue;

        string displayedText;
        switch (status)
        {
            case "0":
                displayedText = "Не выполнено";
                break;
            case "1":
                displayedText = "Выполнено";
                break;
            default:
                displayedText = status;
                break;
        }

        options.Add(new TMP_Dropdown.OptionData(displayedText));
    }

    objectsDropdown.AddOptions(options);
    objectsDropdown.value = 0;
    objectsDropdown.RefreshShownValue();
}}