
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelCompleteManager : MonoBehaviour
{
    public static LevelCompleteManager Instance;

    [Header("Completion UI")]
    public GameObject levelCompletePanel;

    [Header("Buttons")]
    public Button replayButton;
    public Button nextLevelButton;
    public Button mainMenuButton;

    [Header("Scene Settings")]
    public string mainMenuSceneName;
    public string nextLevelSceneName;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        if (replayButton != null)
            replayButton.onClick.AddListener(ReplayLevel);

        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(NextLevel);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);
    }

    public void ShowLevelComplete()
    {
        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("HABITAT RESTORED! Level Completed!");
    }

    public void ReplayLevel()
    {
        Time.timeScale = 1f;

        Debug.Log("RETRY: Reloading Scene1_ForestExploration");

        SceneManager.LoadScene(
            "Scene1_ForestExploration"
        );
    }

    public void NextLevel()
    {
        if (string.IsNullOrEmpty(nextLevelSceneName))
        {
            Debug.LogWarning("Assign the Next Level scene name.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(nextLevelSceneName))
        {
            Debug.LogWarning("Next Level scene is not available in Build Settings.");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(nextLevelSceneName);
    }

    public void ReturnToMainMenu()
    {
        Debug.Log("MAIN MENU BUTTON CLICKED");

        if (string.IsNullOrEmpty(mainMenuSceneName))
        {
            Debug.LogWarning("Assign the Main Menu scene name.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(mainMenuSceneName))
        {
            Debug.LogWarning("Main Menu scene is not available in Build Settings.");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
