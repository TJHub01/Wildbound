
using UnityEngine;
using TMPro;

public class TouristInteraction : MonoBehaviour
{
    [Header("Talk Prompt")]
    public GameObject talkPrompt;
    public Vector3 promptOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Tourist Dialogue")]
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [Header("Mobile Dialogue Buttons")]
    public GameObject talkButton;
    public GameObject continueButton;

    private bool tutorialCompleted = false;

    private bool playerNearby = false;
    private bool dialogueActive = false;

    private RectTransform promptRect;
    private Camera mainCamera;

    public static bool DialogueIsActive { get; private set; } = false;

    // Tutorial message displayed in TMP_Test
    private string tutorialMessage =
    #if UNITY_ANDROID
        "Welcome to Wildbound!\n\n" +
        "Use the joystick to move.\n" +
        "Push the joystick further to run.\n" +
        "Tap JUMP to jump.\n" +
        "Tap PAUSE to pause.\n" +
        "Tap CONTINUE to proceed...";
    #else
        "Welcome to Wildbound!\n\n" +
        "Use A / D to move.\n" +
        "Hold SHIFT to run.\n" +
        "Press SPACE to jump.\n" +
        "Press ESC to pause.\n" +
        "Press SPACE to continue...";
    #endif


    private void Start()
    {
        mainCamera = Camera.main;
        DialogueIsActive = false;

        if (talkButton != null)
            talkButton.SetActive(false);

        if (continueButton != null)
            continueButton.SetActive(false);

        if (talkPrompt != null)
        {
            promptRect = talkPrompt.GetComponent<RectTransform>();
            promptRect.localScale = Vector3.one;
            talkPrompt.SetActive(false);
        }

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (dialogueText != null)
            dialogueText.enabled = false;
    }

    private void LateUpdate()
    {
        if (!playerNearby || talkPrompt == null || dialogueActive)
            return;

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null || promptRect == null)
            return;

        Vector3 screenPosition = mainCamera.WorldToScreenPoint(
            transform.position + promptOffset
        );

        if (screenPosition.z > 0)
            promptRect.position = screenPosition;
    }

    private void Update()
    {
        if (playerNearby &&
            !dialogueActive &&
            !tutorialCompleted &&
            Input.GetKeyDown(KeyCode.T))
        {
            StartTutorialDialogue();
        }
        else if (dialogueActive &&
                 Input.GetKeyDown(KeyCode.Space))
        {
            EndTutorialDialogue();
        }
    }

    public void MobileTalk()
    {
        if (playerNearby && !dialogueActive && !tutorialCompleted)
        {
            StartTutorialDialogue();
        }
    }

    public void MobileContinue()
    {
        if (dialogueActive)
        {
            EndTutorialDialogue();
        }
    }

    private void StartTutorialDialogue()
    {
        if (dialogueText == null)
        {
            Debug.LogError("TMP_Test belum di-assign!");
            return;
        }

        dialogueActive = true;
        DialogueIsActive = true;

        if (talkButton != null)
            talkButton.SetActive(false);

        if (continueButton != null)
            continueButton.SetActive(true);

        if (talkPrompt != null)
            talkPrompt.SetActive(false);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        dialogueText.text = tutorialMessage;
        dialogueText.gameObject.SetActive(true);
        dialogueText.enabled = true;

        Canvas.ForceUpdateCanvases();

        Debug.Log("Tutorial text displayed in TMP_Test.");
    }

    private void EndTutorialDialogue()
    {
        dialogueActive = false;
        DialogueIsActive = false;

        tutorialCompleted = true;

        if (talkButton != null)
            talkButton.SetActive(false);

        if (continueButton != null)
            continueButton.SetActive(false);

        if (dialogueText != null)
            dialogueText.enabled = false;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (talkPrompt != null)
            talkPrompt.SetActive(false);

        ObjectiveManager.Instance.SetObjective("Find Injured Orangutan");

        Debug.Log("Tutorial dialogue completed.");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            if (!tutorialCompleted && !dialogueActive)
            {
                if (talkButton != null)
                    talkButton.SetActive(true);
            }

            if (!dialogueActive && !tutorialCompleted && talkPrompt != null)
                talkPrompt.SetActive(true);

            Debug.Log("ADAM DETECTED TOURIST!");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            if (talkButton != null)
                talkButton.SetActive(false);

            if (talkPrompt != null)
                talkPrompt.SetActive(false);

            if (dialogueActive)
            {
                dialogueActive = false;

                if (continueButton != null)
                    continueButton.SetActive(false);

                if (dialoguePanel != null)
                    dialoguePanel.SetActive(false);

                if (dialogueText != null)
                    dialogueText.enabled = false;
            }

            DialogueIsActive = false;

            Debug.Log("ADAM LEFT TOURIST!");
        }
    }

    private void OnDisable()
    {
        dialogueActive = false;
        DialogueIsActive = false;
    }
}
