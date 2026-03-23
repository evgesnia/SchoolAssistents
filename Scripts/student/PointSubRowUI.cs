using System;
using UnityEngine;
using TMPro;

public class PointSubRowUI : MonoBehaviour
{
    [SerializeField] private TMP_Text dateText;
    [SerializeField] private TMP_Text pointText;

    public void Setup(PointRecord rec)
    {
        if (dateText != null)
        {
            if (DateTime.TryParse(rec.date, out var dt))
            {
                dateText.text = dt.ToString("dd.MM"); 
            }
            else
            {
                dateText.text = rec.date;
            }
        }

        if (pointText != null)
            pointText.text = rec.point.ToString("0.##");
    }
}