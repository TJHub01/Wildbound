using UnityEngine;
using TMPro;
using System.Collections;

public class OrangutanRescue : MonoBehaviour
{
    [Header("Orangutan Animation")]
    public Sprite[] injuredFrames;
    public Sprite[] rescuedFrames;
    public Sprite[] idleFrames;
    public Sprite[] walkLeftFrames;
    public Sprite[] walkRightFrames;

    [Header("First Aid Minigame")]
    public FirstAidMinigame firstAidMinigame;

    [Header("Failure UI")]
    public GameObject rescueFailedPanel;

    [Header("Safe Zone Animations")]
    public Sprite[] sitFrames;
    public Sprite[] sleepFrames;

    [Header("Rescue UI")]
    public TMP_Text rescuePrompt;

    [Header("Mobile Treat Button")]
    public GameObject treatButton;

    [Header("Animation Settings")]
    public float frameDuration = 0.25f;
    public float treatmentDuration = 2f;

    private SpriteRenderer spriteRenderer;

    private bool playerNearby = false;
    private bool treatmentStarted = false;
    private bool rescued = false;

    public bool IsWalking { get; set; } = false;
    public bool FacingRight { get; set; } = true;
    private bool safeZoneRestStarted = false;

    public bool IsRescued
    {
        get { return rescued; }
    }

    private Coroutine animationRoutine;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (treatButton != null)
            treatButton.SetActive(false);

        if (rescuePrompt != null)
            rescuePrompt.gameObject.SetActive(false);

        animationRoutine = StartCoroutine(LoopAnimation(injuredFrames));

        if (rescueFailedPanel != null)
        {
            rescueFailedPanel.SetActive(false);
        }

        if (firstAidMinigame != null)
        {
            firstAidMinigame.OnMinigameFinished += OnFirstAidFinished;
        }
        else
        {
            Debug.LogWarning("First Aid Minigame is not assigned!");
        }
    }

    private void Update()
    {
        if (rescued || treatmentStarted)
        {
            if (treatButton != null)
                treatButton.SetActive(false);

            return;
        }

        bool correctMission =
            ObjectiveManager.Instance != null &&
            ObjectiveManager.Instance.CurrentObjective ==
            "Find Injured Orangutan";

        bool canTreat =
            playerNearby &&
            correctMission &&
            !TouristInteraction.DialogueIsActive;

        if (rescuePrompt != null)
            rescuePrompt.gameObject.SetActive(canTreat);

        if (treatButton != null)
            treatButton.SetActive(canTreat);

        if (canTreat && Input.GetKeyDown(KeyCode.E))
        {
            MobileTreat();
        }
    }

    public void MobileTreat()
    {
        if (rescued || treatmentStarted || !playerNearby)
            return;

        if (TouristInteraction.DialogueIsActive)
            return;

        if (ObjectiveManager.Instance == null ||
            ObjectiveManager.Instance.CurrentObjective !=
            "Find Injured Orangutan")
            return;

        if (firstAidMinigame != null)
        {
            treatmentStarted = true;

            if (rescuePrompt != null)
                rescuePrompt.gameObject.SetActive(false);

            if (treatButton != null)
                treatButton.SetActive(false);

            firstAidMinigame.StartMinigame();
        }
    }

    private IEnumerator LoopAnimation(Sprite[] frames)
    {
        int index = 0;
        Sprite[] previousFrames = null;

        while (true)
        {
            Sprite[] activeFrames = frames;

            if (rescued)
            {
                activeFrames = IsWalking
                    ? (FacingRight ? walkRightFrames : walkLeftFrames)
                    : idleFrames;

                if (activeFrames == null || activeFrames.Length == 0)
                    activeFrames = idleFrames;
            }

            if (activeFrames == null || activeFrames.Length == 0)
            {
                yield return null;
                continue;
            }

            if (activeFrames != previousFrames)
            {
                index = 0;
                previousFrames = activeFrames;
            }

            if (index >= activeFrames.Length)
                index = 0;

            if (spriteRenderer != null && activeFrames[index] != null)
                spriteRenderer.sprite = activeFrames[index];

            index++;

            yield return new WaitForSeconds(
                Mathf.Max(0.01f, frameDuration)
            );
        }
    }

    private IEnumerator PlayAnimationOnce(Sprite[] frames)
    {
        if (frames == null || frames.Length == 0)
            yield break;

        foreach (Sprite frame in frames)
        {
            if (frame != null && spriteRenderer != null)
                spriteRenderer.sprite = frame;

            yield return new WaitForSeconds(
                Mathf.Max(0.01f, frameDuration)
            );
        }
    }

    private IEnumerator TreatOrangutan()
    {
        treatmentStarted = true;

        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        if (rescuePrompt != null)
        {
            rescuePrompt.text = "Applying First Aid...";
            rescuePrompt.gameObject.SetActive(true);
        }

        yield return new WaitForSeconds(treatmentDuration);

        // Play the recovery animation
        yield return StartCoroutine(
            PlayAnimationOnce(rescuedFrames)
        );

        rescued = true;

        if (rescuePrompt != null)
            rescuePrompt.gameObject.SetActive(false);

        if (ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.SetObjective(
                "Escort Orangutan to Sanctuary"
            );
        }

        // Start the healthy idle animation
        animationRoutine = StartCoroutine(
            LoopAnimation(idleFrames)
        );

        Debug.Log("Orangutan successfully rescued!");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            if (treatButton != null)
                treatButton.SetActive(false);

            if (!treatmentStarted && rescuePrompt != null)
                rescuePrompt.gameObject.SetActive(false);
        }
    }

    private void OnFirstAidFinished(bool success)
    {
        if (success)
        {
            Debug.Log("First Aid Successful! Starting recovery.");

            StartCoroutine(TreatOrangutan());
        }
        else
        {
            Debug.Log("First Aid Failed! Rescue unsuccessful.");

            treatmentStarted = true;

            if (rescuePrompt != null)
                rescuePrompt.gameObject.SetActive(false);

            if (firstAidMinigame != null &&
                firstAidMinigame.playerMovementScript != null)
            {
                firstAidMinigame.playerMovementScript.enabled = false;
            }

            if (rescueFailedPanel != null)
            {
                rescueFailedPanel.SetActive(true);
                Time.timeScale = 0f;
            }
            else
            {
                Debug.LogError("Rescue Failed Panel is not assigned!");
            }
        }
    }

    private void OnDestroy()
    {
        if (firstAidMinigame != null)
        {
            firstAidMinigame.OnMinigameFinished -= OnFirstAidFinished;
        }
    }

    public void StartSafeZoneRest()
    {
        if (!rescued || safeZoneRestStarted)
            return;

        safeZoneRestStarted = true;
        IsWalking = false;

        // Stop the existing idle/walking animation
        if (animationRoutine != null)
        {
            StopCoroutine(animationRoutine);
        }

        animationRoutine = StartCoroutine(SafeZoneRestSequence());
    }

    private IEnumerator SafeZoneRestSequence()
    {
        // Stage 1: Sit down
        yield return StartCoroutine(PlayAnimationOnce(sitFrames));

        // Stay sitting briefly
        yield return new WaitForSeconds(2f);

        // Stage 3: Lie down
        yield return StartCoroutine(PlayAnimationOnce(sleepFrames));

        // Keep repeating the sleeping animation
        while (sleepFrames != null &&
               sleepFrames.Length > 0)
        {
            foreach (Sprite frame in sleepFrames)
            {
                if (frame != null && spriteRenderer != null)
                {
                    spriteRenderer.sprite = frame;
                }

                yield return new WaitForSeconds(
                    Mathf.Max(0.01f, frameDuration)
                );
            }
        }
    }

    public void RetryFirstAid()
    {
        if (rescued || firstAidMinigame == null)
            return;

        if (rescueFailedPanel != null)
            rescueFailedPanel.SetActive(false);

        treatmentStarted = false;

        Time.timeScale = 1f;

        // Restore movement before restarting
        if (firstAidMinigame.playerMovementScript != null)
        {
            firstAidMinigame.playerMovementScript.enabled = true;
        }

        treatmentStarted = true;

        firstAidMinigame.StartMinigame();

        Debug.Log("Retrying First Aid Minigame!");
    }

    public void RestoreRescuedState()
    {
        if (rescued)
            return;

        rescued = true;
        treatmentStarted = true;
        IsWalking = false;

        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = StartCoroutine(
            LoopAnimation(idleFrames)
        );

        if (rescuePrompt != null)
            rescuePrompt.gameObject.SetActive(false);

        if (treatButton != null)
            treatButton.SetActive(false);

        Debug.Log("Orangutan rescue state restored!");
    }
}