/*using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DataLoader : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private Palette main, second;
    [SerializeField] private WebManagerStudent manager;

    public void LoadData()
    {
        nameInput.text = WebManagerStudent.userData.playerData.classroom;
    }

    public void SaveData()
    {
        var player = WebManagerStudent.userData.playerData;
        manager.SaveData(player.id, player.classroom);
    }
}*/
