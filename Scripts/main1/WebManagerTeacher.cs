using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

[System.Serializable]
public class TData
{
    public Teacher teacherData;
    public Error1 error1;
}

[System.Serializable]
public class Error1
{
    public string error1Text;
    public bool isError1;
}

[System.Serializable]
public class Teacher
{
    public int id;
    public string classroom;
    public string objects;

    public Teacher() { }

    public Teacher(string nick, string obj)
    {
        classroom = nick;
        objects = obj;
    }

    public void SetNickname(string name) => classroom = name;
}

public class WebManagerTeacher : MonoBehaviour
{
    public static TData tData = new TData();

    [SerializeField] private string targetURL;
    [SerializeField] private UnityEvent OnLogged, OnRegistered, OnError1;

    public enum RequestType { logging, register, save }

    public string GetTeacherData(TData mentor)
    {
        return JsonUtility.ToJson(mentor);
    }

    public TData SetTeacherData(string mentor)
    {
        Debug.Log(mentor);
        return JsonUtility.FromJson<TData>(mentor);
    }

    private void Start()
    {
        tData = new TData();
        tData.error1 = new Error1() { error1Text = "text", isError1 = true };
        tData.teacherData = new Teacher("Yagir", "rus");
    }
    public void SetObjectsDirectly(string objects)
    {
        if (tData == null) tData = new TData();
        if (tData.teacherData == null) tData.teacherData = new Teacher();

        tData.teacherData.objects = objects;
    }
    public void SetClassroomDirectly(string classroomCsv)
    {
        if (tData == null) tData = new TData();
        if (tData.teacherData == null) tData.teacherData = new Teacher();
        tData.teacherData.classroom = classroomCsv;
    }

    public void Login(string login, string password)
    {
        StopAllCoroutines();
        if (CheckName(login) && CheckPassword(password))
        {
            Logging(login, password);
        }
        else
        {
            tData.error1.error1Text = "Маленькая длина, необходимо больше символов";
            OnError1.Invoke();
        }
    }

    public void Registration(string login, string password, string password2, string classroom, string objects)
    {
        StopAllCoroutines();
        if (CheckName(login) && CheckPassword(password) && CheckPassword(password2) && CheckClassroomCsv(classroom) && CheckObjects(objects) && password == password2)
        {
            Registering(login, password, password2, classroom, objects);
        }
        else
        {
            tData.error1.error1Text = "Маленькая длина, необходимо больше символов или не выбран класс(ы)";
            OnError1.Invoke();
            Debug.Log(login + ", " + password + ", " + classroom + ", " + objects);
        }
    }
    private string CleanInput(string s)
    {
        if (s == null) return "";
        return s.Trim()
            .Replace("\u200B", "")
            .Replace("\u200C", "")
            .Replace("\u200D", "")
            .Replace("\uFEFF", "");
    }

    public bool CheckClassroomCsv(string toCheck)
    {
        toCheck = CleanInput(toCheck);
        if (string.IsNullOrEmpty(toCheck)) return false;

        string[] parts = toCheck.Split(',');
        bool hasAny = false;

        foreach (var p in parts)
        {
            string s = CleanInput(p);
            if (string.IsNullOrEmpty(s)) continue;
            hasAny = true;
            if (s.Length < 2 || s.Length > 5) return false;
        }

        return hasAny;
    }

    public bool CheckObjects(string toCheck)
    {
        toCheck = CleanInput(toCheck);

        return toCheck.Length > 3 && toCheck.Length < 20;
    }

    public bool CheckName(string toCheck)
    {
        toCheck = CleanInput(toCheck);
        return toCheck.Length > 3 && toCheck.Length < 50;
    }

    public bool CheckPassword(string toCheck)
    {
        toCheck = CleanInput(toCheck);
        return toCheck.Length > 3 && toCheck.Length < 16;
    }

    public void SaveData(int id, string classroomCsv)
    {
        StopAllCoroutines();
        SaveProgress(id, classroomCsv);
    }

    public void Logging(string login, string password)
    {
        WWWForm form = new WWWForm();
        form.AddField("type", RequestType.logging.ToString());
        form.AddField("login", login);
        form.AddField("password", password);
        StartCoroutine(SendData(form, RequestType.logging));
    }

    public void Registering(string login, string password1, string password2, string classroomCsv, string objects)
    {
        WWWForm form = new WWWForm();
        form.AddField("type", RequestType.register.ToString());
        form.AddField("login", login);
        form.AddField("password1", password1);
        form.AddField("password2", password2);
        form.AddField("classroom", classroomCsv);
        form.AddField("objects", objects);
        StartCoroutine(SendData(form, RequestType.register));
    }

    public void SaveProgress(int id, string classroomCsv)
    {
        WWWForm form = new WWWForm();
        form.AddField("type", RequestType.save.ToString());
        form.AddField("id", id);
        form.AddField("classroom", classroomCsv);
        StartCoroutine(SendData(form, RequestType.save));
    }

    IEnumerator SendData(WWWForm form, RequestType type)
    {
        using (UnityWebRequest www = UnityWebRequest.Post(targetURL, form))
        {
            yield return www.SendWebRequest();
#if UNITY_2020_1_OR_NEWER
            if (www.result != UnityWebRequest.Result.Success)
#else
            if (www.isNetworkError || www.isHttpError)
#endif
            {
                Debug.Log(www.error);
            }
            else
            {
                var mentor = SetTeacherData(www.downloadHandler.text);
                if (!mentor.error1.isError1)
                {
                    if (type != RequestType.save)
                    {
                        tData = mentor;
                        if (type == RequestType.logging) OnLogged.Invoke();
                        else OnRegistered.Invoke();
                    }
                }
                else
                {
                    tData = mentor;
                    OnError1.Invoke();
                }
            }
        }
    }
}