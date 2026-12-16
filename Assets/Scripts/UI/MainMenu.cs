using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        LoadScene("Gameplay");
    }

    private void LoadScene(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
