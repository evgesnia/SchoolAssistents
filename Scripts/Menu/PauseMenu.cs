using UnityEngine;
using UnityEngine.SceneManagement;
public class PauseMenu :MonoBehaviour
{
    public bool pauseGame;
    public GameObject pauseGameMenu;

    void Updata()
    {
        if ( pauseGame)
        {
            Resume();
        }
        else 
        {
            Pause();
        }
    }
    public void Resume()
    {
        pauseGameMenu.SetActive(false);
        Time.timeScale = 1f;
        pauseGame = false;
    }
    public void Pause()
    {
        pauseGameMenu.SetActive(true);
        Time.timeScale = 0f;
        pauseGame = true;
    }
    public void LosdMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}
