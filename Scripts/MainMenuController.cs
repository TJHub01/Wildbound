
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("Scene1_ForestExploration");
    }

    public void OpenSettings()
    {
        SceneManager.LoadScene("SettingScene");
    }

    public void ExitGame()
    {
        Application.Quit();

        // Untuk menguji fungsi Exit dalam Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
