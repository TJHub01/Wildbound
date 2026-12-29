using UnityEngine;
using TMPro;

public class ConservationPoints : MonoBehaviour
{
    public static ConservationPoints Instance;

    [Header("Points UI")]
    public TMP_Text pointsText;

    [Header("Game Settings")]
    public bool resetPointsOnStart = false;

    private static int totalPoints = 0;

    public static int TotalPoints => totalPoints;

    private void Awake()
    {
        Instance = this;
        UpdatePointsUI();
    }

    private void Start()
    {
        int savedPoints;

        if (WildboundSaveManager.TryConsumeLoadedPoints(
            out savedPoints))
        {
            totalPoints = savedPoints;
        }
        else if (resetPointsOnStart)
        {
            totalPoints = 0;
        }

        UpdatePointsUI();
    }

    public void AddPoints(int amount)
    {
        if (amount <= 0)
            return;

        totalPoints += amount;

        UpdatePointsUI();

        Debug.Log("Conservation Points: " + totalPoints);
    }

    private void UpdatePointsUI()
    {
        if (pointsText != null)
        {
            pointsText.text =
                "Conservation Points: " + totalPoints;
        }
    }
}