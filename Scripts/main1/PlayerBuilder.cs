using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerBuilder : MonoBehaviour
{
    [SerializeField] private Renderer mainR, secondR;
    [SerializeField] private TMP_Text nicknameT;
    
    public void ChangeNickName(TMP_Text newName)
    {
        nicknameT.text = newName.text;
        WebManagerStudent.userData.playerData.classroom = newName.text;
    }
}
