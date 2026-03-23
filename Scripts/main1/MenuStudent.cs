using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MenuStudent : MonoBehaviour
{
    [System.Serializable]
    public class MenuLogin
    {
        public TMP_InputField login, password;
    }
    [System.Serializable]
    public class MenuRegistration
    {
        public TMP_InputField login, password1, password2;
        [HideInInspector] public string selectedClass; 
    }
    public MenuLogin loginWindow;
    public MenuRegistration registrationWindow;
    [SerializeField] private WebManagerStudent webManager;
    [Header("Class dropdown (one choice)")]
    [SerializeField] private TMP_Dropdown classDropdown;
    [SerializeField] private List<string> availableClasses = new List<string>()
    {
        "10A", "10B", "11A", "11B"
    };

    private void Awake()
    {
        SetupClassDropdown();
    }

    private void OnDestroy()
    {
        if (classDropdown != null)
            classDropdown.onValueChanged.RemoveListener(OnClassDropdownChanged);
    }

    private void SetupClassDropdown()
    {
        if (classDropdown == null) return;

        classDropdown.ClearOptions();
        classDropdown.AddOptions(availableClasses);
        classDropdown.onValueChanged.AddListener(OnClassDropdownChanged);

        if (availableClasses.Count > 0)
            OnClassDropdownChanged(classDropdown.value);
    }

    private void OnClassDropdownChanged(int index)
    {
        if (classDropdown == null) return;
        if (index < 0 || index >= classDropdown.options.Count) return;

        registrationWindow.selectedClass = CleanInput(classDropdown.options[index].text);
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

    public void Login()
    {
        string login = CleanInput(loginWindow.login.text);
        string pass  = CleanInput(loginWindow.password.text);
        webManager.Login(login, pass);
    }

    public void Register()
    {
        string login = CleanInput(registrationWindow.login.text);
        string p1    = CleanInput(registrationWindow.password1.text);
        string p2    = CleanInput(registrationWindow.password2.text);
        string classroom = CleanInput(registrationWindow.selectedClass);

        webManager.Registration(login, p1, p2, classroom);
    }

    public void SetAvailableClasses(List<string> classes)
    {
        availableClasses = new List<string>(classes);
        SetupClassDropdown();
    }
}