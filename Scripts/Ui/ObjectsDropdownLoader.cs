using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class ObjectsDropdownLoader : MonoBehaviour
{
    [Header("Ссылка на PHP-скрипт")]
    [SerializeField] private string phpUrl = "http://localhost/get_objects.php";

    [Header("Dropdown")]
    [SerializeField] private TMP_Dropdown objectsDropdown;

    [System.Serializable]
    private class ObjectsResponse
    {
        public bool success;
        public List<string> objects;
        public string error;
    }

    private void Start()
    {
        if (objectsDropdown == null)
        {
            Debug.LogError("ObjectsDropdownLoader: не назначен TMP_Dropdown в инспекторе");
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

            ObjectsResponse response = JsonUtility.FromJson<ObjectsResponse>(json);

            if (response == null || !response.success)
            {
                Debug.LogError("Ошибка в ответе сервера: " + (response != null ? response.error : "response == null"));
                yield break;
            }

            FillDropdown(response.objects);
        }
    }

    private void FillDropdown(List<string> objects)
    {
        objectsDropdown.ClearOptions();

        List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();

        options.Add(new TMP_Dropdown.OptionData("Выберите предмет"));

        foreach (var obj in objects)
        {
            if (string.IsNullOrWhiteSpace(obj)) continue;
            options.Add(new TMP_Dropdown.OptionData(obj));
        }

        objectsDropdown.AddOptions(options);
        objectsDropdown.value = 0;
        objectsDropdown.RefreshShownValue();
    }
    
}