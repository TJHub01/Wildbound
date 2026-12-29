using UnityEngine;

public class OrangutanFollow : MonoBehaviour
{
    [Header("Follow Settings")]
    public Transform player;
    public float followSpeed = 2f;
    public float followDistance = 1.5f;

    private OrangutanRescue rescueSystem;

    private void Start()
    {
        rescueSystem = GetComponent<OrangutanRescue>();
    }

    private void Update()
    {
        if (player == null || rescueSystem == null)
            return;

        if (!rescueSystem.IsRescued)
            return;

        float distanceX = player.position.x - transform.position.x;

        if (Mathf.Abs(distanceX) > followDistance)
        {
            rescueSystem.IsWalking = true;
            rescueSystem.FacingRight = distanceX > 0;

            Vector3 targetPosition = transform.position;

            targetPosition.x =
                player.position.x -
                Mathf.Sign(distanceX) * followDistance;

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                followSpeed * Time.deltaTime
            );
        }
        else
        {
            rescueSystem.IsWalking = false;
        }
    }
}
