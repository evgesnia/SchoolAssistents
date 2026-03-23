using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ErrorText : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    public void DisplayError()
    {
        gameObject.SetActive(true);
        text.text = "Error: " + WebManagerStudent.userData.error.errorText;
        text.text = "Error: " + WebManagerTeacher.tData.error1.error1Text;
    }
}
