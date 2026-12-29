using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [Header("Pause Menu")]
    public GameObject pausePanel;

    [Header("Mobile UI")]
    public GameObject mobileControls;

    [Header("Gameplay HUD")]
    public GameObject objectiveText;
    public GameObject conservationPointsText;
    public GameObject talkPrompt;

    private bool isPaused = false;

    private void Start()
    {
        if (pausePanel == null)
        {
            Debug.LogError("PausePanel is not assigned!");
            return;
        }

        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("ESC KEY DETECTED!");

            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        Debug.Log("PAUSE GAME");

        if (pausePanel == null)
            return;

        if (mobileControls != null)
            mobileControls.SetActive(false);

        if (objectiveText != null)
            objectiveText.SetActive(false);

        if (conservationPointsText != null)
            conservationPointsText.SetActive(false);

        if (talkPrompt != null)
            talkPrompt.SetActive(false);

        pausePanel.SetActive(true);

        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        Debug.Log("RESUME GAME");

        if (pausePanel == null)
            return;

        pausePanel.SetActive(false);

        if (mobileControls != null)
            mobileControls.SetActive(true);

        if (objectiveText != null)
            objectiveText.SetActive(true);

        if (conservationPointsText != null)
            conservationPointsText.SetActive(true);

        if (talkPrompt != null)
            talkPrompt.SetActive(true);

        Time.timeScale = 1f;
        isPaused = false;
    }

    public void ExitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
