using UnityEngine;
using UnityEngine.SceneManagement;

public class StudentMenu :MonoBehaviour
{
    public void PlayGame1()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex +2);
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("exit");
    }
}
