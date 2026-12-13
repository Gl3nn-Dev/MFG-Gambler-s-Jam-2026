using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public static MenuManager menuManager;

    void Awake()
    {
        if(menuManager == null) menuManager = this;
    }

    public void Play()
    {
        SceneManager.LoadScene("Cutscene");
    }

    public void Discord()
    {
        Application.OpenURL("https://discord.gg/nKtRmmzYUt");
    }

    public void Game()
    {
        SceneManager.LoadScene("Test");
    }
}
