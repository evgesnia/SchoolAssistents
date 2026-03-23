using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PointRowUI : MonoBehaviour
{
    [Header("UI ссылки")]
    [SerializeField] private TMP_Text subjectText;
    [SerializeField] private TMP_Text avgPointText;
    [SerializeField] private Transform recordsParent;

    [Header("Префаб подстроки (дата + оценка)")]
    [SerializeField] private PointSubRowUI recordPrefab;

    [Header("Доп. префаб после каждой записи")]
    [SerializeField] private GameObject extraPrefab;

    private readonly List<GameObject> spawnedRecords = new List<GameObject>();

    public void Setup(SubjectPointsItem data)
    {
        if (subjectText != null)
            subjectText.text = data.@object;

        if (avgPointText != null)
            avgPointText.text = data.avgPoint.ToString("0.00");

        ClearRecords();

        if (data.records == null || data.records.Length == 0 || recordPrefab == null || recordsParent == null)
            return;

        foreach (var rec in data.records)
        {
            PointSubRowUI ui = Instantiate(recordPrefab, recordsParent);
            spawnedRecords.Add(ui.gameObject);
            ui.Setup(rec);

            if (extraPrefab != null)
            {
                GameObject extra = Instantiate(extraPrefab, recordsParent);
                spawnedRecords.Add(extra);
            }
        }
    }

    private void ClearRecords()
    {
        foreach (GameObject go in spawnedRecords)
        {
            if (go != null)
                Destroy(go);
        }
        spawnedRecords.Clear();
    }
}