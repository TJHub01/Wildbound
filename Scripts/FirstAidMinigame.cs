using UnityEngine;
using TMPro;
using System;

public class FirstAidMinigame : MonoBehaviour
{
    [Header("Sound Effects")]
    public AudioClip successSound;
    public AudioClip failureSound;

    private AudioSource audioSource;

    [Header("Minigame UI")]
    public GameObject minigamePanel;
    public RectTransform timingBar;
    public RectTransform timingMarker;
    public RectTransform successZone;

    public TMP_Text progressText;
    public TMP_Text timerText;

    [Header("Minigame Settings")]
    public int requiredSuccesses = 3;
    public int maximumMistakes = 3;
    public float timeLimit = 20f;
    public float markerSpeed = 400f;
    
    [Header("Player Controls")]
    public PlayerAnimationController playerMovementScript;

    private bool wasMovementEnabled;

    [Header("Testing")]
    public bool testOnStart = false;

    private int successes;
    private int mistakes;

    private float remainingTime;
    private float markerPosition;
    private float direction = 1f;
    private float previousTimeScale = 1f;

    private bool isPlaying = false;

    public event Action<bool> OnMinigameFinished;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (minigamePanel != null)
            minigamePanel.SetActive(false);

        if (testOnStart)
            StartMinigame();
    }

    private void Update()
    {
        if (!isPlaying)
            return;

        // Countdown timer
        remainingTime -= Time.unscaledDeltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateUI();
            FinishMinigame(false);
            return;
        }

        MoveMarker();

        // Player attempts treatment
        if (Input.GetKeyDown(KeyCode.Space))
        {
            CheckTiming();
        }

        UpdateUI();
    }

    public void StartMinigame()
    {
        if (isPlaying)
            return;

        if (minigamePanel == null ||
            timingBar == null ||
            timingMarker == null ||
            successZone == null)
        {
            Debug.LogError(
                "First Aid Minigame references are missing!"
            );
            return;
        }

        successes = 0;
        mistakes = 0;
        remainingTime = timeLimit;

        float limit = GetMarkerLimit();

        markerPosition = -limit;
        direction = 1f;

        UpdateMarkerPosition();

        previousTimeScale = Time.timeScale;

        // Disable player movement during minigame
        if (playerMovementScript != null)
        {
            wasMovementEnabled = playerMovementScript.enabled;
            playerMovementScript.enabled = false;
        }

        minigamePanel.SetActive(true);

        // Pause normal gameplay
        Time.timeScale = 0f;

        isPlaying = true;

        UpdateUI();

        Debug.Log("First Aid Minigame Started!");
    }

    private float GetMarkerLimit()
    {
        return Mathf.Max(
            0f,
            (timingBar.rect.width -
             timingMarker.rect.width) / 2f
        );
    }

    private void MoveMarker()
    {
        float limit = GetMarkerLimit();

        markerPosition +=
            direction * markerSpeed * Time.unscaledDeltaTime;

        if (markerPosition >= limit)
        {
            markerPosition = limit;
            direction = -1f;
        }
        else if (markerPosition <= -limit)
        {
            markerPosition = -limit;
            direction = 1f;
        }

        UpdateMarkerPosition();
    }

    private void UpdateMarkerPosition()
    {
        Vector2 position = timingMarker.anchoredPosition;

        position.x = markerPosition;

        timingMarker.anchoredPosition = position;
    }

    public void MobileTap()
    {
        if (!isPlaying)
            return;

        CheckTiming();
    }

    private void CheckTiming()
    {
        float targetCenter = successZone.anchoredPosition.x;
        float targetHalfWidth = successZone.rect.width / 2f;

        bool successfulHit =
            markerPosition >= targetCenter - targetHalfWidth &&
            markerPosition <= targetCenter + targetHalfWidth;

        if (successfulHit)
        {
            successes++;

            Debug.Log("Treatment successful: " + successes);
        }
        else
        {
            mistakes++;

            Debug.Log("Treatment mistake: " + mistakes);
        }

        if (successes >= requiredSuccesses)
        {
            FinishMinigame(true);
            return;
        }

        if (mistakes >= maximumMistakes)
        {
            FinishMinigame(false);
            return;
        }

        // Restart marker for next attempt
        markerPosition = -GetMarkerLimit();
        direction = 1f;

        UpdateMarkerPosition();
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (progressText != null)
        {
            progressText.text =
                "Successful Attempts: " +
                successes + " / " + requiredSuccesses;
        }

        if (timerText != null)
        {
            timerText.text =
                "Time Remaining: " +
                Mathf.CeilToInt(remainingTime);
        }
    }

    private void FinishMinigame(bool success)
    {
        if (!isPlaying)
            return;

        isPlaying = false;

        if (minigamePanel != null)
            minigamePanel.SetActive(false);

        Time.timeScale = previousTimeScale;

        // Restore player movement
        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = wasMovementEnabled;
        }

        if (success)
        {
            Debug.Log("FIRST AID SUCCESSFUL!");
        }
        else
        {
            Debug.Log("FIRST AID FAILED!");
        }

        OnMinigameFinished?.Invoke(success);
    }

    private void OnDisable()
    {
        if (isPlaying)
        {
            isPlaying = false;
            Time.timeScale = previousTimeScale;

            if (playerMovementScript != null)
            {
                playerMovementScript.enabled = wasMovementEnabled;
            }
        }
    }
}