using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

[System.Serializable]
public class UserData
{
    public Player playerData;
    public Error error;
}
[System.Serializable]
public class Error
{
    public string errorText;
    public bool isError;
}
[System.Serializable]
public class Player
{
    public int id;
    public string classroom;
    public int points;

    public Player() { }

    public Player(string nick)
    {
        classroom = nick;
    }

    public void SetNickname(string name) => classroom = name;
}

public class WebManagerStudent : MonoBehaviour
{
    public static UserData userData = new UserData();
    [SerializeField] private string targetURL;

    [SerializeField] private UnityEvent OnLogged, OnRegistered, OnError;

    private static bool _initialized = false;

    private void Awake()
    {
        if (_initialized)
        {
            Destroy(gameObject);
            return;
        }

        _initialized = true;
        DontDestroyOnLoad(gameObject);
    }
    public enum RequestType
    {
        logging, register, save
    }
    
    public string GetUserData(UserData data)
    {
        return JsonUtility.ToJson(data);
    }

    public UserData SetUserData(string data)
    {
        print(data);
        return JsonUtility.FromJson<UserData>(data);
    }
    
    private void Start()
    {
        userData.error = new Error() {errorText = "", isError = true};
        userData.playerData = new Player("Yagir");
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
            userData.error.errorText = "Маленькая длина, необходимо больше символов";
            OnError.Invoke();
        }
    }
    public void Registration(string login, string password, string password2, string classroom)
    {
        StopAllCoroutines();
        if (CheckName(login) && CheckPassword(password)
        && CheckPassword(password2) && CheckClass(classroom) && password == password2)
        {
            Registering(login, password, password2, classroom);
        }
        else
        {
            userData.error.errorText = "Маленькая длина, необходимо больше символов";
            OnError.Invoke();
        }
    }

    public bool CheckName(string toCheck)
    {
        toCheck = toCheck.Trim();
        if (toCheck.Length > 3 && toCheck.Length < 50)
        {
            return true;
        }
        return false;
    }
    public bool CheckPassword(string toCheck)
    {
        toCheck = toCheck.Trim();
        if (toCheck.Length > 6 && toCheck.Length < 16)
        {
            return true;
        }
        return false;
    }
    public bool CheckClass(string toCheck)
{
    toCheck = toCheck.Trim();
    return toCheck.Length >= 2 && toCheck.Length <= 5; 
}

    public void SaveData(int id, string classroom)
    {
        StopAllCoroutines();
        SaveProgress(id, classroom);
    }
    
    public void Logging(string login, string password)
    {
        WWWForm form = new WWWForm();
        form.AddField("type", RequestType.logging.ToString());
        form.AddField("login", login);
        form.AddField("password", password);
        StartCoroutine(SendData(form, RequestType.logging));
    }
    
    public void Registering(string login, string password1, string password2, string classroom)
    {
        WWWForm form = new WWWForm();
        form.AddField("type", RequestType.register.ToString());
        form.AddField("login", login);
        form.AddField("password1", password1);
        form.AddField("password2", password2);
        form.AddField("classroom", classroom);
        StartCoroutine(SendData(form, RequestType.register));
    }
    public void SaveProgress(int id, string classroom)
    {
        WWWForm form = new WWWForm();
        form.AddField("type", RequestType.save.ToString());
        form.AddField("id", id);
        form.AddField("classroom", classroom);
        StartCoroutine(SendData(form, RequestType.save));
    }
    
    IEnumerator SendData(WWWForm form, RequestType type)
    {
        using (UnityWebRequest www = UnityWebRequest.Post(targetURL, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.Log(www.error);
            }
            else
            {
                var data = SetUserData(www.downloadHandler.text);
                if (!data.error.isError)
                {
                    if (type != RequestType.save)
                    {
                        userData = data;
                        if (type == RequestType.logging)
                        {
                            OnLogged.Invoke();
                        }
                        else
                        {
                            OnRegistered.Invoke();
                        }
                    }
                }
                else
                {
                    userData = data;
                    OnError.Invoke();
                }
            }
        }
    }
}
