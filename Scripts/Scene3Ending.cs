using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class Scene3Ending : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject finalDialoguePanel;
    public TMP_Text finalDialogueText;

    [Header("Ending UI")]
    public GameObject gameEndingPanel;
    public TMP_Text finalPointsText;
    
    [Header("Scene Navigation")]
    public string scene1Name;
    public string mainMenuSceneName;


    private int dialogueIndex = 0;
    private bool dialogueStarted = false;

    private string[] dialogues =
    {
        "Tourist: Thank you for helping us protect the forest!",

        "Tourist: Because of your efforts, our wildlife now has a safer home.",

        "Tourist: The orangutan, sun bear and hornbill are all safe!",

        "Tourist: Every small action can make a big difference in conservation.",

        "Tourist: Thank you for becoming a wildlife conservation hero!"
    };

    private void Start()
    {
        if (finalDialoguePanel != null)
            finalDialoguePanel.SetActive(false);

        if (gameEndingPanel != null)
            gameEndingPanel.SetActive(false);

        StartCoroutine(StartFinalDialogue());
    }

    private IEnumerator StartFinalDialogue()
    {
        yield return null;

        if (ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.SetObjective(
                "Listen to the Tourist"
            );
        }

        dialogueIndex = 0;
        dialogueStarted = true;

        if (finalDialoguePanel != null)
            finalDialoguePanel.SetActive(true);

        ShowDialogue();
    }

    private void ShowDialogue()
    {
        if (finalDialogueText != null)
            finalDialogueText.text = dialogues[dialogueIndex];
    }

    public void NextDialogue()
    {
        if (!dialogueStarted)
            return;

        dialogueIndex++;

        if (dialogueIndex < dialogues.Length)
        {
            ShowDialogue();
        }
        else
        {
            ShowGameEnding();
        }
    }

    private void ShowGameEnding()
    {
        dialogueStarted = false;

        if (finalDialoguePanel != null)
            finalDialoguePanel.SetActive(false);

        if (gameEndingPanel != null)
            gameEndingPanel.SetActive(true);

        if (ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.SetObjective(
                "Conservation Mission Complete!"
            );
        }

        if (finalPointsText != null)
        {
            finalPointsText.text =
                "Total Conservation Points: " +
                ConservationPoints.TotalPoints;
        }

        Debug.Log("Wildbound Game Completed!");
    }

    public void PlayAgain()
    {
        if (string.IsNullOrEmpty(scene1Name))
        {
            Debug.LogError("Scene 1 name is not assigned!");
            return;
        }

        SceneManager.LoadScene(scene1Name);
    }

    public void ReturnToMainMenu()
    {
        if (string.IsNullOrEmpty(mainMenuSceneName))
        {
            Debug.LogError("Main Menu scene name is not assigned!");
            return;
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }
}