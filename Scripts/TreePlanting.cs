using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TreePlanting : MonoBehaviour
{
    [Header("Existing Planting Objects")]
    public GameObject saplingPrefab;
    public Slider plantingProgress;
    public GameObject plantingPrompt;
    public GameObject treesToReveal;

    [Header("Mobile Plant Button")]
    public GameObject plantButton;

    [Header("Planting Minigame UI")]
    public GameObject plantingMinigamePanel;
    public TMP_Text instructionText;

    [Header("Minigame Buttons")]
    public Button digButton;
    public Button saplingButton;
    public Button soilButton;
    public Button waterButton;
    public GameObject retryButton;

    [Header("Rewards")]
    public int plantingReward = 50;

    [Header("Level Completion")]
    public float walkDistanceBeforeComplete = 2f;

    private bool playerNearby = false;
    private bool planted = false;

    public bool IsPlanted
    {
        get { return planted; }
    }

    private bool levelCompleted = false;
    private bool minigameActive = false;

    private int currentStep = 0;

    private Transform playerTransform;
    private Vector3 plantingPosition;

    private void Start()
    {
        if (plantingPrompt != null)
            plantingPrompt.SetActive(false);

        if (plantButton != null)
            plantButton.SetActive(false);

        if (plantingProgress != null)
        {
            plantingProgress.value = 0f;
            plantingProgress.gameObject.SetActive(false);
        }

        if (plantingMinigamePanel != null)
            plantingMinigamePanel.SetActive(false);

        if (treesToReveal != null)
            treesToReveal.SetActive(false);
    }

    private void Update()
    {
        if (planted)
        {
            CheckPlayerMovement();
            return;
        }

        if (!playerNearby)
            return;

        // Press T to open minigame
        if (Input.GetKeyDown(KeyCode.T)
            && !minigameActive
            && plantingMinigamePanel != null
            && !plantingMinigamePanel.activeSelf)
        {
            OpenMinigame();
        }
    }

    public void MobilePlant()
    {
        if (planted || !playerNearby || minigameActive)
            return;

        if (plantingMinigamePanel != null &&
            plantingMinigamePanel.activeSelf)
            return;

        OpenMinigame();
    }

    private void OpenMinigame()
    {
        minigameActive = true;
        currentStep = 0;

        plantingMinigamePanel.SetActive(true);

        SetPlantingButtons(true);

        if (retryButton != null)
            retryButton.SetActive(false);

        if (instructionText != null)
        {
            instructionText.text =
                "Step 1: Choose the correct action!";
        }

        if (plantingPrompt != null)
            plantingPrompt.SetActive(false);

        if (plantButton != null)
            plantButton.SetActive(false);
    }

    private void SetPlantingButtons(bool enabled)
    {
        if (digButton != null)
            digButton.interactable = enabled;

        if (saplingButton != null)
            saplingButton.interactable = enabled;

        if (soilButton != null)
            soilButton.interactable = enabled;

        if (waterButton != null)
            waterButton.interactable = enabled;
    }

    public void SelectPlantingStep(int selectedStep)
    {
        if (!minigameActive || planted)
            return;

        if (selectedStep == currentStep)
        {
            currentStep++;

            if (currentStep >= 4)
            {
                CompleteMinigame();
            }
            else
            {
                if (instructionText != null)
                {
                    instructionText.text =
                        "Correct! Step " +
                        (currentStep + 1) +
                        ": Choose the next action!";
                }
            }
        }
        else
        {
            FailMinigame();
        }
    }

    private void FailMinigame()
    {
        minigameActive = false;

        if (instructionText != null)
        {
            instructionText.text =
                "Wrong Step! Planting Failed!";
        }

        SetPlantingButtons(false);

        if (retryButton != null)
            retryButton.SetActive(true);
    }

    public void RetryMinigame()
    {
        if (!playerNearby || planted)
            return;

        OpenMinigame();
    }

    private void CompleteMinigame()
    {
        minigameActive = false;

        PlantTree();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !planted)
        {
            playerNearby = true;
            playerTransform = other.transform;

            if (plantingPrompt != null &&
                (plantingMinigamePanel == null ||
                !plantingMinigamePanel.activeSelf))
            {
                plantingPrompt.SetActive(true);
            }

            if (plantButton != null &&
                !minigameActive &&
                (plantingMinigamePanel == null ||
                !plantingMinigamePanel.activeSelf))
            {
                plantButton.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            minigameActive = false;

            if (plantingPrompt != null)
                plantingPrompt.SetActive(false);

            if (plantButton != null)
                plantButton.SetActive(false);

            if (plantingMinigamePanel != null)
                plantingMinigamePanel.SetActive(false);

            if (plantingProgress != null)
            {
                plantingProgress.value = 0f;
                plantingProgress.gameObject.SetActive(false);
            }
        }
    }

    private void PlantTree()
    {
        if (planted)
            return;

        if (treesToReveal == null)
        {
            Debug.LogError(
                "Trees To Reveal is not assigned!"
            );
            return;
        }

        treesToReveal.SetActive(true);

        planted = true;

        // Award points once
        if (ConservationPoints.Instance != null)
        {
            ConservationPoints.Instance.AddPoints(
                plantingReward
            );
        }

        // Remember player's position
        if (playerTransform != null)
            plantingPosition = playerTransform.position;

        // Update objective
        if (ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.SetObjective(
                "Go to the restoration area"
            );
        }

        if (plantingPrompt != null)
            plantingPrompt.SetActive(false);

        if (plantButton != null)
            plantButton.SetActive(false);

        if (plantingMinigamePanel != null)
            plantingMinigamePanel.SetActive(false);

        Debug.Log("All trees planted successfully!");
    }

    private void CheckPlayerMovement()
    {
        if (levelCompleted || playerTransform == null)
            return;

        float distanceWalked = Mathf.Abs(
            playerTransform.position.x -
            plantingPosition.x
        );

        if (distanceWalked >= walkDistanceBeforeComplete)
        {
            levelCompleted = true;

            if (LevelCompleteManager.Instance != null)
            {
                LevelCompleteManager.Instance
                    .ShowLevelComplete();
            }
            else
            {
                Debug.LogError(
                    "LevelCompleteManager not found!"
                );
            }
        }
    }

    public void RestorePlantedState()
    {
        planted = true;
        minigameActive = false;

        if (treesToReveal != null)
            treesToReveal.SetActive(true);

        if (plantingPrompt != null)
            plantingPrompt.SetActive(false);

        if (plantingMinigamePanel != null)
            plantingMinigamePanel.SetActive(false);

        if (plantingProgress != null)
            plantingProgress.gameObject.SetActive(false);

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerTransform = player.transform;
            plantingPosition = player.transform.position;
        }

        Debug.Log("Tree planting state restored!");
    }
}