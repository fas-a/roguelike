using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioClip bgmMusic;

    private void Start()
    {
        if (bgmMusic != null)
            AudioManager.Instance?.PlayMusic(bgmMusic);
    }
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
