using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuTeacher : MonoBehaviour
{
    [System.Serializable]
    public class MenuLogin1
    {
        public TMP_InputField login, password;
    }

    [System.Serializable]
    public class MenuRegistration1
{
    public TMP_InputField login, password1, password2;
    [HideInInspector] public List<string> selectedClasses = new List<string>();
    [HideInInspector] public string objectsValue;
}

    public MenuLogin1 loginWindow;
    public MenuRegistration1 registrationWindow;

    [SerializeField] private WebManagerTeacher webManagerTeacher;
    [SerializeField] private TMP_Dropdown objectsDropdown;
    [SerializeField] private Transform classesContainer;
    [SerializeField] private GameObject classTogglePrefab;
    [SerializeField] private List<string> availableClasses = new List<string>()
    {
        "10A", "10B", "11A", "11B"
    };

    private void Awake()
    {
        FillClassToggles();

        if (objectsDropdown != null)
        {
            objectsDropdown.onValueChanged.AddListener(OnObjectsDropdownChanged);
            OnObjectsDropdownChanged(objectsDropdown.value);
        }
    }
    private void FillClassToggles()
    {
        if (classesContainer == null || classTogglePrefab == null) return;
        for (int i = classesContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(classesContainer.GetChild(i).gameObject);
        }

        registrationWindow.selectedClasses.Clear();

        for (int i = 0; i < availableClasses.Count; i++)
        {
            string className = availableClasses[i];
            GameObject go = Instantiate(classTogglePrefab, classesContainer);
           UnityEngine.UI.Toggle tg = go.GetComponent<UnityEngine.UI.Toggle>();
            if (tg == null)
            {
                Debug.LogWarning("Prefab doesn't have Toggle component");
                continue;
            }
            TMP_Text tmp = go.GetComponentInChildren<TMP_Text>();
            if (tmp != null) tmp.text = className;
            else
            {
                UnityEngine.UI.Text txt = go.GetComponentInChildren<UnityEngine.UI.Text>();
                if (txt != null) txt.text = className;
            }
            tg.onValueChanged.AddListener((isOn) => OnClassToggleChanged(className, isOn));
        }
    }

    private void OnClassToggleChanged(string className, bool isOn)
    {
        if (isOn)
        {
            if (!registrationWindow.selectedClasses.Contains(className))
                registrationWindow.selectedClasses.Add(className);
        }
        else
        {
            if (registrationWindow.selectedClasses.Contains(className))
                registrationWindow.selectedClasses.Remove(className);
        }
        if (webManagerTeacher != null)
        {
            webManagerTeacher.SetClassroomDirectly(StringListToCsv(registrationWindow.selectedClasses));
        }
    }
    private string StringListToCsv(List<string> list)
    {
        if (list == null || list.Count == 0) return "";

        List<string> cleaned = new List<string>(list.Count);
        foreach (var s in list)
        {
            if (string.IsNullOrWhiteSpace(s)) continue;
            string c = CleanInput(s);
            if (!string.IsNullOrEmpty(c)) cleaned.Add(c);
        }
        return string.Join(",", cleaned);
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
    private void OnDestroy()
    {
        if (objectsDropdown != null)
            objectsDropdown.onValueChanged.RemoveListener(OnObjectsDropdownChanged);
    }
    private void OnObjectsDropdownChanged(int index)
    {
        if (objectsDropdown == null) return;
        registrationWindow.objectsValue = objectsDropdown.options[index].text;
        if (webManagerTeacher != null)
        {
            webManagerTeacher.SetObjectsDirectly(registrationWindow.objectsValue);
        }
    }
    public void Login()
    {
        string login = CleanInput(loginWindow.login.text);
        string pass  = CleanInput(loginWindow.password.text);
        webManagerTeacher.Login(login, pass);
    }

    public void Register()
    {
        string login = CleanInput(registrationWindow.login.text);
        string p1    = CleanInput(registrationWindow.password1.text);
        string p2    = CleanInput(registrationWindow.password2.text);
        string obj    = CleanInput(registrationWindow.objectsValue);
        string classroomCsv = StringListToCsv(registrationWindow.selectedClasses);

        webManagerTeacher.Registration(login, p1, p2, classroomCsv, obj);
    }

    public void SetAvailableClasses(List<string> classes)
    {
        availableClasses = new List<string>(classes);
        FillClassToggles();
    }
}