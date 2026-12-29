using UnityEngine;

public class SafeZone : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public OrangutanRescue orangutan;
    public OrangutanFollow orangutanFollow;
    public LevelCompleteManager levelCompleteManager;

    [Header("Safe Zone Settings")]
    public float arrivalDistance = 2.5f;

    private bool completed = false;

    private void Update()
    {
        if (completed)
            return;

        if (player == null || orangutan == null)
            return;

        if (!orangutan.IsRescued)
            return;

        // Check horizontal distance on the flat forest path
        float playerDistance = Mathf.Abs(
            player.position.x - transform.position.x
        );

        float orangutanDistance = Mathf.Abs(
            orangutan.transform.position.x - transform.position.x
        );

        if (playerDistance <= arrivalDistance &&
            orangutanDistance <= arrivalDistance)
        {
            CompleteRescue();
        }
    }

    private void CompleteRescue()
    {
        completed = true;

        // Stop following Adam
        if (orangutanFollow != null)
        {
            orangutanFollow.enabled = false;
        }

        // Start sitting and sleeping animation
        if (orangutan != null)
        {
            orangutan.StartSafeZoneRest();
        }

        // Award conservation points
        if (ConservationPoints.Instance != null)
        {
            ConservationPoints.Instance.AddPoints(50);
        }

        // Complete the mission
        if (ObjectiveManager.Instance != null)
        {
            ObjectiveManager.Instance.SetObjective(
                "Orangutan Rescue Complete!"
            );
        }

        if (levelCompleteManager != null)
        {
            levelCompleteManager.ShowLevelComplete();
        }

        Debug.Log("SUCCESS: Orangutan reached Safe Zone!");
    }
}